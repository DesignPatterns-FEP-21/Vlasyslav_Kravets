using MiniDB.Interfaces;
using MiniDB.Models;
using MiniDB.Persistence;

namespace MiniDB.Transactions;

public class TransactionManager : IUnitOfWork
{
    private readonly Database _db;
    private Dictionary<string, List<Row>>? _snapshot;

    public TransactionManager(Database db) => _db = db;

   public void Begin()
{
    _snapshot = new Dictionary<string, List<Row>>();
    foreach (var kv in _db.Tables)
    {
 
        var clone = kv.Value.Rows
            .Select(r => r.Clone()) 
            .ToList();

        _snapshot[kv.Key] = clone;
    }
}

    public void Commit()
    {
        _snapshot = null; 
    }

    public void Rollback()
    {
        if (_snapshot == null) return;

        foreach (var kv in _snapshot)
        {
            var table = _db.GetTable(kv.Key) as Table;
            if (table != null)
            {
                table.ReplaceRows(kv.Value); 
            }
        }

        _snapshot = null;
    }
}
