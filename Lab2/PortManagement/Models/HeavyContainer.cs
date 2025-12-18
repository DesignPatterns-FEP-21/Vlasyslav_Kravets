namespace PortManagement.Models;

public class HeavyContainer : Container
{
    public HeavyContainer(int id, int weight) : base(id, weight) { }
    public override double Consumption() => 3.0 * Weight;
}
