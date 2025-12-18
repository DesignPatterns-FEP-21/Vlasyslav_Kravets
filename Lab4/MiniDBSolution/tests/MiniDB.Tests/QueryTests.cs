using Xunit;
using MiniDB.Persistence;
using MiniDB.Models;
using MiniDB.Query;
using System.Collections.Generic;

namespace MiniDB.Tests
{
    public class QueryTests
    {
        [Fact]
        public void SimpleQuery_Count_Sum_Avg()
        {
            var db = Database.Create("qdb");
            var t = db.Builder("nums")
                .AddColumn("id", new IntegerType(), false, true)
                .AddColumn("val", new IntegerType(), true)
                .Build();

            t.Insert(new Dictionary<string, object?> { { "id", 1 }, { "val", 10 } });
            t.Insert(new Dictionary<string, object?> { { "id", 2 }, { "val", 30 } });
            t.Insert(new Dictionary<string, object?> { { "id", 3 }, { "val", null } });

            var q = new SimpleQuery(t.Rows);
            Assert.Equal(3, q.Execute().Count);
            Assert.Equal(40, q.Sum("val"));
            Assert.Equal(20, q.Avg("val"));
        }
    }
}
