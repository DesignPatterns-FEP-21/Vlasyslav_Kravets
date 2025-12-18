using PortManagement.Models;

namespace PortManagement.Interfaces;

public interface IShip
{
    bool SailTo(Port p);
    void ReFuel(double newFuel);
    bool Load(Container cont);
    bool UnLoad(Container cont);
}
