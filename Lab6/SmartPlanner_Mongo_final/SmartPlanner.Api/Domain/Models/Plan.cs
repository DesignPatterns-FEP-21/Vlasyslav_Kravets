using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartPlanner.Api.Domain.Models;

public class Plan
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Location { get; set; } = null!;

    [BsonRepresentation(BsonType.ObjectId)]
    public string? WeatherRecordId { get; set; }

    public WeatherRecord? WeatherRecord { get; set; }

    public string UserId { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Activity> Activities { get; set; } = new();
}
