using PortManagement.Models;

namespace PortManagement.Services;

public static class ContainerFactory
{
    public static Container Create(int id, int weight, string? type = null)
    {
        return type switch
        {
            "R" => new RefrigeratedContainer(id, weight),
            "L" => new LiquidContainer(id, weight),
            _ => (weight <= 3000)
                ? new BasicContainer(id, weight)
                : new HeavyContainer(id, weight)
        };
    }
}
