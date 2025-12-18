using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartPlanner.Api.Domain.Models;

public class Activity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public int Priority { get; set; }
}
