using MiniDB.Models;
using System.Collections.Generic;

namespace MiniDB.Interfaces
{
    public interface IRepository
    {
        void CreateTable(Table table);
        ITable GetTable(string name);
        bool ContainsTable(string name);
        IReadOnlyDictionary<string, ITable> Tables { get; }

        // Replace table used by TransactionManager to restore snapshots (clean API, no reflection)
        void ReplaceTable(string name, Table table);
    }
}
