using PortManagement.Interfaces;

namespace PortManagement.Models;

public class Port : IPort
{
    public int ID { get; }
    public double Latitude { get; }
    public double Longitude { get; }
    public List<Container> Containers { get; } = new();
    public List<Ship> History { get; } = new();
    public List<Ship> Current { get; } = new();

    public Port(int id, double lat, double lon)
    {
        ID = id;
        Latitude = lat;
        Longitude = lon;
    }

    public void IncomingShip(Ship s)
    {
        if (!Current.Contains(s)) Current.Add(s);
        if (!History.Contains(s)) History.Add(s);
    }

    public void OutgoingShip(Ship s) => Current.Remove(s);

    public double GetDistance(Port other)
    {
        double dx = Latitude - other.Latitude;
        double dy = Longitude - other.Longitude;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
