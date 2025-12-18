using MiniDB.Models;
using System.Collections.Generic;

namespace MiniDB
{
    public class TableBuilder
    {
        private readonly string _name;
        private readonly List<Column> _cols = new();
        private readonly Persistence.Database _db;

        public TableBuilder(string name, Persistence.Database db)
        {
            _name = name;
            _db = db;
        }

        public TableBuilder AddColumn(string name, DataType type, bool nullable = true, bool primaryKey = false, (string, string)? foreignKey = null)
        {
            _cols.Add(new Column(name, type, nullable, primaryKey, foreignKey));
            return this;
        }

        public Table Build()
        {
            var t = new Table(_name, _cols);
            _db.CreateTable(t);
            return t;
        }
    }
}
