namespace MiniDB.Models;

public class Row
{
    public int Id { get; internal set; }
    public Dictionary<string, object?> Data { get; private set; }

    public Row()
    {
        Data = new Dictionary<string, object?>();
    }

    public Row(Dictionary<string, object?> data)
    {
        Data = new Dictionary<string, object?>(data);
    }

    public Row Clone()
    {
        return new Row
        {
            Id = this.Id,
            Data = new Dictionary<string, object?>(this.Data)
        };
    }
}
