using Xunit;
using MiniDB.Persistence;
using MiniDB.Models;
using System.Collections.Generic;

namespace MiniDB.Tests
{
    public class DatabaseTests
    {
        [Fact]
        public void CanCreateTablesAndInsert()
        {
            var db = Database.Create("test_db");
            var users = db.Builder("users")
                .AddColumn("id", new IntegerType(), false, true)
                .AddColumn("name", new StringType(50), false)
                .Build();

            var r = users.Insert(new Dictionary<string, object?> { { "id", 1 }, { "name", "Alice" } });
            Assert.Equal(1, users.Rows.Count);
            Assert.Equal(1, r.Id);
        }

        [Fact]
        public void FKValidationThrowsIfMissingTarget()
        {
            var db = Database.Create("test_db2");
            // Create orders with FK to missing table -> should throw when adding table
            var cols = new[] {
                new Column("id", new IntegerType(), false, true),
                new Column("user_id", new IntegerType(), false, false, ("no_table","id"))
            };
            var orders = new Table("orders", cols);
            Assert.Throws<System.ArgumentException>(() => db.CreateTable(orders));
        }
    }
}
