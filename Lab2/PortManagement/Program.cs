using PortManagement.Services;

namespace PortManagement;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Симуляція запущена...");

        var operations = JsonReader.Read("input.json");

        var engine = new SimulationEngine();
        engine.Execute(operations);

        OutputFormatter.Save(engine, "output.json");

        Console.WriteLine("Результат збережено у output.json");
    }
}
