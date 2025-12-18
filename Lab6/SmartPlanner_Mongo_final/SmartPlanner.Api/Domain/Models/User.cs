namespace SmartPlanner.Api.Domain.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
}
