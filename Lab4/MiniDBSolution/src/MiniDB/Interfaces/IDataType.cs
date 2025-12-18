namespace MiniDB.Interfaces
{
    public interface IDatabase : IRepository
    {
        string Name { get; }
        string ToJson();
        void FromJson(string json);
        TableBuilder Builder(string name);
    }
}
