namespace MiniDB.Interfaces
{
    public interface IDataType
    {
        string Name { get; }
        bool Validate(object? value);
    }
}
