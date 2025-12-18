using MiniDB.Interfaces;

namespace MiniDB.Models
{
    public class Column
    {
        public string Name { get; }
        public IDataType Type { get; }
        public bool Nullable { get; }
        public bool PrimaryKey { get; }
        public (string Table, string Column)? ForeignKey { get; }

        public Column(string name, IDataType type, bool nullable = true, bool primaryKey = false, (string, string)? foreignKey = null)
        {
            Name = name;
            Type = type;
            Nullable = nullable;
            PrimaryKey = primaryKey;
            ForeignKey = foreignKey;
        }

        public bool Validate(object? value)
        {
            if (value == null) return Nullable;
            return Type.Validate(value);
        }
    }
}
