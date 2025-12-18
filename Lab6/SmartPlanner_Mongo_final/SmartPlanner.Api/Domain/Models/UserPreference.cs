using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartPlanner.Api.Domain.Models;

public class UserPreference
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string? PreferredTypesJson { get; set; }
    public string? AvoidTypesJson { get; set; }
    public int WorkingHoursStart { get; set; }
    public int WorkingHoursEnd { get; set; }
    public bool WeekendMode { get; set; }
}
