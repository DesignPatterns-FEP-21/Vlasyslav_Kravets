using PortManagement.Interfaces;

namespace PortManagement.Models;

public class Ship : IShip
{
    public int ID { get; }
    public double Fuel { get; private set; }
    public Port CurrentPort { get; private set; }
    public int TotalWeightCapacity { get; }
    public int MaxNumberOfAllContainers { get; }
    public int MaxNumberOfHeavyContainers { get; }
    public int MaxNumberOfRefrigeratedContainers { get; }
    public int MaxNumberOfLiquidContainers { get; }
    public double FuelConsumptionPerKM { get; }

    private List<Container> containers = new();

    public Ship(int id, Port currentPort, int totalWeightCapacity,
                int maxContainers, int maxHeavy, int maxRefrigerated, int maxLiquid,
                double fuelConsumption)
    {
        ID = id;
        CurrentPort = currentPort;
        TotalWeightCapacity = totalWeightCapacity;
        MaxNumberOfAllContainers = maxContainers;
        MaxNumberOfHeavyContainers = maxHeavy;
        MaxNumberOfRefrigeratedContainers = maxRefrigerated;
        MaxNumberOfLiquidContainers = maxLiquid;
        FuelConsumptionPerKM = fuelConsumption;
    }

    public bool SailTo(Port p)
    {
        double distance = CurrentPort.GetDistance(p);
        double requiredFuel = distance * (FuelConsumptionPerKM + containers.Sum(c => c.Consumption()));
        if (Fuel >= requiredFuel)
        {
            Fuel -= requiredFuel;
            CurrentPort.OutgoingShip(this);
            CurrentPort = p;
            p.IncomingShip(this);
            return true;
        }
        return false;
    }

    public void ReFuel(double newFuel) => Fuel += newFuel;

    public bool Load(Container cont)
    {
        if (!Services.Validator.CanLoad(this, cont)) return false;
        containers.Add(cont);
        return true;
    }

    public bool UnLoad(Container cont) => containers.Remove(cont);

    public List<Container> GetCurrentContainers() => containers.OrderBy(c => c.ID).ToList();
}
