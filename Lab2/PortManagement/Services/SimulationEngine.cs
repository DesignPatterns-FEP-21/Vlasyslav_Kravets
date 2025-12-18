using System.Text.Json;
using PortManagement.Models;

namespace PortManagement.Services;

public class SimulationEngine
{
    public Dictionary<int, Port> Ports { get; } = new();
    public Dictionary<int, Ship> Ships { get; } = new();
    public Dictionary<int, Container> Containers { get; } = new();

    public void Execute(List<Dictionary<string, JsonElement>> operations)
    {
        foreach (var op in operations)
        {
            string action = op["action"].GetString() ?? "";

            switch (action)
            {
                case "create_port":
                    CreatePort(op); break;
                case "create_ship":
                    CreateShip(op); break;
                case "create_container":
                    CreateContainer(op); break;
                case "load_container":
                    LoadContainer(op); break;
                case "unload_container":
                    UnloadContainer(op); break;
                case "sail_ship":
                    SailShip(op); break;
                case "refuel_ship":
                    RefuelShip(op); break;
            }
        }
    }

    private void CreatePort(Dictionary<string, JsonElement> op)
    {
        int id = op["id"].GetInt32();
        double lat = op["latitude"].GetDouble();
        double lon = op["longitude"].GetDouble();
        Ports[id] = new Port(id, lat, lon);
        Console.WriteLine($"Порт {id} створено ({lat}, {lon})");
    }

    private void CreateShip(Dictionary<string, JsonElement> op)
    {
        int id = op["id"].GetInt32();
        int portId = op["port_id"].GetInt32();
        var port = Ports[portId];
        var ship = new Ship(
            id,
            port,
            op["total_weight_capacity"].GetInt32(),
            op["max_all_containers"].GetInt32(),
            op["max_heavy_containers"].GetInt32(),
            op["max_refrigerated_containers"].GetInt32(),
            op["max_liquid_containers"].GetInt32(),
            op["fuel_consumption_per_km"].GetDouble()
        );
        Ships[id] = ship;
        port.IncomingShip(ship);
        Console.WriteLine($"Корабель {id} створено у порту {portId}");
    }

    private void CreateContainer(Dictionary<string, JsonElement> op)
    {
        int id = op["id"].GetInt32();
        int weight = op["weight"].GetInt32();
        string? type = op.ContainsKey("type") ? op["type"].GetString() : null;
        Containers[id] = ContainerFactory.Create(id, weight, type);
        Console.WriteLine($"Контейнер {id} створено ({Containers[id].GetType().Name})");
    }

    private void LoadContainer(Dictionary<string, JsonElement> op)
    {
        int shipId = op["ship_id"].GetInt32();
        int contId = op["container_id"].GetInt32();
        var ship = Ships[shipId];
        var cont = Containers[contId];

        if (ship.Load(cont))
            Console.WriteLine($"Контейнер {contId} завантажено на корабель {shipId}");
        else
            Console.WriteLine($"Не вдалося завантажити контейнер {contId} на корабель {shipId}");
    }

    private void UnloadContainer(Dictionary<string, JsonElement> op)
    {
        int shipId = op["ship_id"].GetInt32();
        int contId = op["container_id"].GetInt32();
        var ship = Ships[shipId];
        var cont = Containers[contId];

        if (ship.UnLoad(cont))
        {
            ship.CurrentPort.Containers.Add(cont);
            Console.WriteLine($"Контейнер {contId} вивантажено у порт {ship.CurrentPort.ID}");
        }
        else
            Console.WriteLine($"Контейнер {contId} не знайдено на кораблі {shipId}");
    }

    private void SailShip(Dictionary<string, JsonElement> op)
    {
        int shipId = op["ship_id"].GetInt32();
        int destId = op["destination_port_id"].GetInt32();
        var ship = Ships[shipId];
        var dest = Ports[destId];
        bool success = ship.SailTo(dest);
        Console.WriteLine(success
            ? $"Корабель {shipId} прибув у порт {destId}"
            : $"Недостатньо палива для руху корабля {shipId}");
    }

    private void RefuelShip(Dictionary<string, JsonElement> op)
    {
        int shipId = op["ship_id"].GetInt32();
        double amount = op["amount"].GetDouble();
        Ships[shipId].ReFuel(amount);
        Console.WriteLine($"Корабель {shipId} заправлено на {amount}");
    }
}
