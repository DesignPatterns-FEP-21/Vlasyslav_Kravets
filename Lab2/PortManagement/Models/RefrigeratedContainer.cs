namespace PortManagement.Models;

public class RefrigeratedContainer : HeavyContainer
{
    public RefrigeratedContainer(int id, int weight) : base(id, weight) { }
    public override double Consumption() => 5.0 * Weight;
}
