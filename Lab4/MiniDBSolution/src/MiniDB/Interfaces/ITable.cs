using MiniDB.Models;
using System.Collections.Generic;

namespace MiniDB.Interfaces
{
    public interface ITable : IEnumerable<Row>
    {
        string Name { get; }
        IReadOnlyDictionary<string, Column> Columns { get; }
        IReadOnlyList<Row> Rows { get; }

        Row Insert(Dictionary<string, object?> data);
        Row? GetById(int id);
        void Update(int id, Dictionary<string, object?> data);
        bool Delete(int id);

        // For snapshot/restore
        Table CloneShallow();
    }
}
