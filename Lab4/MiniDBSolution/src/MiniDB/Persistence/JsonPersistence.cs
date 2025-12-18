using System.Text.Json;

namespace MiniDB.Persistence
{
    public static class JsonPersistence
    {
        public static string Serialize(Database db) => db.ToJson();
        public static void Deserialize(Database db, string json) => db.FromJson(json);
    }
}
