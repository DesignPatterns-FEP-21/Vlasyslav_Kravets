using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartPlanner.Api.Domain.Models;

public class WeatherRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Location { get; set; } = "";

    public DateTime Date { get; set; }

    public string Condition { get; set; } = "";

    [BsonRepresentation(BsonType.Double)]
    public double Temperature { get; set; }

    [BsonRepresentation(BsonType.Int32)]
    public int Humidity { get; set; }

    [BsonIgnoreIfNull]
    public string? RawJson { get; set; }
}
