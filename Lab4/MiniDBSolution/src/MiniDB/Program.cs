using System;
using MiniDB.Persistence;
using MiniDB.Models;
using MiniDB.Query;
using MiniDB.Transactions;

namespace MiniDB
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== MINI IN-MEMORY DB: SOLID Demonstration ===\n");

            var db = Database.Create("demo_db");
            Console.WriteLine($"Базу даних '{db.Name}' створено успішно.\n");

            var users = db.Builder("users")
                .AddColumn("id", new IntegerType(), nullable: false, primaryKey: true)
                .AddColumn("name", new StringType(50), nullable: false)
                .AddColumn("age", new IntegerType(), nullable: true)
                .Build();

            var orders = db.Builder("orders")
                .AddColumn("id", new IntegerType(), nullable: false, primaryKey: true)
                .AddColumn("user_id", new IntegerType(), nullable: false)
                .AddColumn("product", new StringType(100), nullable: false)
                .Build();

            Console.WriteLine("Таблиці 'users' і 'orders' створено успішно.\n");

            users.Insert(new() { { "id", 1 }, { "name", "Alice" }, { "age", 30 } });
            users.Insert(new() { { "id", 2 }, { "name", "Bob" }, { "age", 25 } });

            orders.Insert(new() { { "id", 1 }, { "user_id", 1 }, { "product", "Book" } });
            orders.Insert(new() { { "id", 2 }, { "user_id", 2 }, { "product", "Pen" } });

            Console.WriteLine("Дані успішно додано:");
            Console.WriteLine($"  Користувачів: {users.Rows.Count}");
            Console.WriteLine($"  Замовлень: {orders.Rows.Count}\n");

            Console.WriteLine("Вибірка користувачів віком > 26:");
            var query = new SimpleQuery(users)
            .Where(r => Convert.ToInt32(r.Data["age"]) > 26)
            .Select("name", "age");

            foreach (var row in query.Execute())
            {
                Console.WriteLine($"  - {row.Data["name"]}, {row.Data["age"]} років");
            }
            Console.WriteLine();

            double sumAges = new SimpleQuery(users).Sum("age");
            double avgAge = new SimpleQuery(users).Avg("age");
            Console.WriteLine($"Сума віку користувачів: {sumAges}");
            Console.WriteLine($"Середній вік користувачів: {avgAge:F1}\n");

            Console.WriteLine("З’єднання таблиць users + orders (INNER JOIN):");
            var joined = JoinedTable.InnerJoin(users, orders, "id", "user_id");
            foreach (var r in joined.Rows)
            {
                Console.WriteLine($"  - {r.Data["users.name"]} купив(ла) {r.Data["orders.product"]}");
            }
            Console.WriteLine();

            Console.WriteLine("Тест транзакцій:");
            var tx = new TransactionManager(db);
            tx.Begin();
            users.Insert(new() { { "id", 3 }, { "name", "Charlie" }, { "age", 40 } });
            Console.WriteLine($"  ➕ Додано користувача, тепер {users.Rows.Count} запис(и).");

            tx.Rollback();
            Console.WriteLine($"  🔁 Після ROLLBACK знову {users.Rows.Count} користувачі.\n");

            tx.Begin();
            users.Insert(new() { { "id", 4 }, { "name", "Diana" }, { "age", 29 } });
            tx.Commit();
            Console.WriteLine($"  ✅ COMMIT виконано, тепер користувачів: {users.Rows.Count}\n");

            var json = db.ToJson();
            Console.WriteLine("Збереження бази у JSON формат:");
            Console.WriteLine(json.Substring(0, Math.Min(json.Length, 400)) + "...");
            Console.WriteLine("\n=== Кінець демонстрації ===");
        }
    }
}