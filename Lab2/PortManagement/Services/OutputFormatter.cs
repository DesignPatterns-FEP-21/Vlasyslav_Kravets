using System.Text.Json;
using PortManagement.Models;

namespace PortManagement.Services;

public static class OutputFormatter
{
    public static void Save(SimulationEngine engine, string outputPath)
    {
        var output = new SortedDictionary<string, object>();

        foreach (var port in engine.Ports.Values.OrderBy(p => p.ID))
        {
            var portObj = new Dictionary<string, object>
            {
                ["lat"] = Math.Round(port.Latitude, 2),
                ["lon"] = Math.Round(port.Longitude, 2),
                ["basic_container"] = port.Containers.Where(c => c is BasicContainer).Select(c => c.ID).OrderBy(id => id).ToList(),
                ["heavy_container"] = port.Containers.Where(c => c is HeavyContainer && c is not (RefrigeratedContainer or LiquidContainer)).Select(c => c.ID).OrderBy(id => id).ToList(),
                ["refrigerated_container"] = port.Containers.Where(c => c is RefrigeratedContainer).Select(c => c.ID).OrderBy(id => id).ToList(),
                ["liquid_container"] = port.Containers.Where(c => c is LiquidContainer).Select(c => c.ID).OrderBy(id => id).ToList()
            };

            foreach (var ship in port.Current.OrderBy(s => s.ID))
            {
                var shipObj = new Dictionary<string, object>
                {
                    ["fuel_left"] = Math.Round(ship.Fuel, 2),
                    ["basic_container"] = ship.GetCurrentContainers().Where(c => c is BasicContainer).Select(c => c.ID).OrderBy(id => id).ToList(),
                    ["heavy_container"] = ship.GetCurrentContainers().Where(c => c is HeavyContainer && c is not (RefrigeratedContainer or LiquidContainer)).Select(c => c.ID).OrderBy(id => id).ToList(),
                    ["refrigerated_container"] = ship.GetCurrentContainers().Where(c => c is RefrigeratedContainer).Select(c => c.ID).OrderBy(id => id).ToList(),
                    ["liquid_container"] = ship.GetCurrentContainers().Where(c => c is LiquidContainer).Select(c => c.ID).OrderBy(id => id).ToList()
                };

                portObj[$"ship_{ship.ID}"] = shipObj;
            }

            output[$"Port {port.ID}"] = portObj;
        }

        string jsonOut = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(outputPath, jsonOut);
    }
}
