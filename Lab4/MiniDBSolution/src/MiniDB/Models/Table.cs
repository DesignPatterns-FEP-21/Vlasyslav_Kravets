using MiniDB.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniDB.Models
{
    public class Table : ITable
    {
        public string Name { get; }
        private readonly Dictionary<string, Column> _columns;
        private List<Row> _rows = new();
        private int _nextId = 1;

        public Table(string name, IEnumerable<Column> columns)
        {
            Name = name;
            _columns = columns.ToDictionary(c => c.Name, c => c);
        }

        public IReadOnlyDictionary<string, Column> Columns => _columns;
        public IReadOnlyList<Row> Rows => _rows.AsReadOnly();

        public Row Insert(Dictionary<string, object?> data)
        {
            // Validate all columns
            foreach (var col in _columns.Values)
            {
                data.TryGetValue(col.Name, out var val);
                if (!col.Validate(val))
                    throw new ArgumentException($"Invalid value for column '{col.Name}'");
            }

            // Primary key uniqueness
            var pkCols = _columns.Values.Where(c => c.PrimaryKey).ToList();
            foreach (var pk in pkCols)
            {
                if (data.TryGetValue(pk.Name, out var v) && v != null)
                {
                    if (_rows.Any(r => r.Data.ContainsKey(pk.Name) && Equals(r.Data[pk.Name], v)))
                        throw new ArgumentException($"Duplicate primary key '{pk.Name}' = {v}");
                }
                else if (!pk.Nullable)
                {
                    throw new ArgumentException($"Primary key '{pk.Name}' cannot be null");
                }
            }

            var row = new Row();
            row.Id = _nextId++;
            foreach (var c in _columns.Values)
            {
                row.Data[c.Name] = data.ContainsKey(c.Name) ? data[c.Name] : null;
            }
            _rows.Add(row);
            return row;
        }

        public Row? GetById(int id) => _rows.FirstOrDefault(r => r.Id == id);

        public void Update(int id, Dictionary<string, object?> data)
        {
            var row = GetById(id) ?? throw new KeyNotFoundException($"Row id={id} not found");
            foreach (var kv in data)
            {
                if (!_columns.ContainsKey(kv.Key)) throw new ArgumentException($"Unknown column {kv.Key}");
                var col = _columns[kv.Key];
                if (!col.Validate(kv.Value)) throw new ArgumentException($"Invalid value for column '{kv.Key}'");
                row.Data[kv.Key] = kv.Value;
            }
        }

        public bool Delete(int id)
        {
            var row = GetById(id);
            if (row == null) return false;
            return _rows.Remove(row);
        }

        public Table CloneShallow()
        {
            var clone = new Table(Name, _columns.Values.Select(c => new Column(c.Name, c.Type, c.Nullable, c.PrimaryKey, c.ForeignKey)));
            // copy rows and preserve Ids and nextId
            foreach (var r in _rows)
            {
                var d = new Dictionary<string, object?>(r.Data);
                var nr = clone.Insert(d);
                nr.Id = r.Id;
            }
            clone._nextId = _nextId;
            return clone;

            
        }

        public void ReplaceRows(List<Row> newRows)
        {
            _rows = newRows;
            _nextId = _rows.Any() ? _rows.Max(r => r.Id) + 1 : 1;
        }

        public IEnumerator<Row> GetEnumerator() => _rows.GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
