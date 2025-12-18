namespace PortManagement.Models;

public class LiquidContainer : HeavyContainer
{
    public LiquidContainer(int id, int weight) : base(id, weight) { }
    public override double Consumption() => 4.0 * Weight;
}
