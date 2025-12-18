namespace PortManagement.Models;

public abstract class Container
{
    public int ID { get; }
    public int Weight { get; }

    protected Container(int id, int weight)
    {
        ID = id;
        Weight = weight;
    }

    public abstract double Consumption();

    public override bool Equals(object obj)
    {
        if (obj is Container other)
            return ID == other.ID && Weight == other.Weight && GetType() == other.GetType();
        return false;
    }

    public override int GetHashCode() => (ID, Weight, GetType()).GetHashCode();
}
