using Xunit;
using MiniDB.Persistence;
using MiniDB.Models;
using MiniDB.Transactions;
using System.Collections.Generic;

namespace MiniDB.Tests
{
    public class TransactionTests
    {
        [Fact]
        public void RollbackRestoresState()
        {
            var db = Database.Create("txdb");
            var users = db.Builder("users")
                .AddColumn("id", new IntegerType(), false, true)
                .AddColumn("name", new StringType(50), false)
                .Build();

            var tm = new TransactionManager(db);
            tm.Begin();
            users.Insert(new Dictionary<string, object?> { { "id", 1 }, { "name", "A" } });
            Assert.Single(users.Rows);  
            tm.Rollback();
            Assert.Empty(users.Rows);
        }

        [Fact]
        public void CommitKeepsChanges()
        {
            var db = Database.Create("txdb2");
            var users = db.Builder("users")
                .AddColumn("id", new IntegerType(), false, true)
                .AddColumn("name", new StringType(50), false)
                .Build();

            var tm = new TransactionManager(db);
            tm.Begin();
            users.Insert(new Dictionary<string, object?> { { "id", 1 }, { "name", "A" } });
            tm.Commit();
            Assert.Single(users.Rows);
        }
    }
}
