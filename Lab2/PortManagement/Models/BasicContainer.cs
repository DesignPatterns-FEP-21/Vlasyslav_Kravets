namespace PortManagement.Models;

public class BasicContainer : Container
{
    public BasicContainer(int id, int weight) : base(id, weight) { }
    public override double Consumption() => 2.5 * Weight;
}
