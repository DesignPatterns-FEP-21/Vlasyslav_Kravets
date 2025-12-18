using MiniDB.Interfaces;
using MiniDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace MiniDB.Persistence
{
    public class Database : IDatabase, IRepository
    {
        private readonly Dictionary<string, ITable> _tables = new();
        public string Name { get; }

        public Database(string name = "mini_db")
        {
            Name = name;
        }

        // Factory method to quickly create DB (not singleton to support tests easily)
        public static Database Create(string name = "mini_db") => new Database(name);

        public void CreateTable(Table table)
        {
            if (_tables.ContainsKey(table.Name)) throw new ArgumentException($"Table {table.Name} already exists");
            // Validate FK references if any (table must reference existing table)
            foreach (var col in table.Columns.Values)
            {
                if (col.ForeignKey.HasValue)
                {
                    var (tname, cname) = col.ForeignKey.Value;
                    if (!_tables.ContainsKey(tname)) throw new ArgumentException($"Foreign key references unknown table {tname}");
                    if (!_tables[tname].Columns.ContainsKey(cname)) throw new ArgumentException($"Foreign key references unknown column {cname} in {tname}");
                }
            }
            _tables[table.Name] = table;
        }

        public ITable GetTable(string name)
        {
            if (!_tables.ContainsKey(name)) throw new KeyNotFoundException($"Table {name} not found");
            return _tables[name];
        }

        public bool ContainsTable(string name) => _tables.ContainsKey(name);

        public IReadOnlyDictionary<string, ITable> Tables => _tables;

        public void ReplaceTable(string name, Table table)
        {
            if (!_tables.ContainsKey(name)) throw new KeyNotFoundException($"Table {name} not found for ReplaceTable");
            _tables[name] = table;
        }

        public string ToJson()
        {
            var dto = _tables.ToDictionary(
                kv => kv.Key,
                kv =>
                {
                    var t = kv.Value as Table;
                    return new
                    {
                        columns = t.Columns.Values.Select(c => new
                        {
                            name = c.Name,
                            type = c.Type.Name,
                            nullable = c.Nullable,
                            primary = c.PrimaryKey,
                            foreign = c.ForeignKey == null ? null : new[] { c.ForeignKey.Value.Table, c.ForeignKey.Value.Column }
                        }),
                        rows = t.Rows.Select(r => r.Data)
                    };
                }
            );
            return JsonSerializer.Serialize(new { name = Name, tables = dto }, new JsonSerializerOptions { WriteIndented = true });
        }

        public void FromJson(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var tablesProp = root.GetProperty("tables");
            // Clear existing
            _tables.Clear();
            foreach (var tableProp in tablesProp.EnumerateObject())
            {
                var tname = tableProp.Name;
                var tval = tableProp.Value;
                var cols = new List<Column>();
                foreach (var c in tval.GetProperty("columns").EnumerateArray())
                {
                    var cname = c.GetProperty("name").GetString()!;
                    var ctype = c.GetProperty("type").GetString()!;
                    bool nullable = c.GetProperty("nullable").GetBoolean();
                    bool primary = c.GetProperty("primary").GetBoolean();
                    (string, string)? fk = null;
                    if (c.TryGetProperty("foreign", out var f) && f.ValueKind == JsonValueKind.Array)
                    {
                        var ft0 = f[0].GetString()!;
                        var ft1 = f[1].GetString()!;
                        fk = (ft0, ft1);
                    }
                    DataType dt = ctype switch
                    {
                        "int" => new IntegerType(),
                        "string" => new StringType(),
                        "bool" => new BooleanType(),
                        "date" => new DateType(),
                        _ => new StringType()
                    };
                    cols.Add(new Column(cname, dt, nullable, primary, fk));
                }
                var table = new Table(tname, cols);
                foreach (var r in tval.GetProperty("rows").EnumerateArray())
                {
                    var dict = new Dictionary<string, object?>();
                    foreach (var p in r.EnumerateObject())
                    {
                        // Attempt parse simple types
                        var v = p.Value;
                        object? val = v.ValueKind switch
                        {
                            JsonValueKind.Number when v.TryGetInt32(out var i) => i,
                            JsonValueKind.String => v.GetString(),
                            JsonValueKind.True => true,
                            JsonValueKind.False => false,
                            _ => null
                        };
                        dict[p.Name] = val;
                    }
                    table.Insert(dict);
                }
                _tables[tname] = table;
            }
        }

        public TableBuilder Builder(string name) => new TableBuilder(name, this);
    }
}
