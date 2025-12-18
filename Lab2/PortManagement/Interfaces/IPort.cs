using PortManagement.Models;

namespace PortManagement.Interfaces;

public interface IPort
{
    void IncomingShip(Ship s);
    void OutgoingShip(Ship s);
}
