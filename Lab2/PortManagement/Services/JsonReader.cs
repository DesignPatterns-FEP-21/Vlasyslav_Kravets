using System.Text.Json;

namespace PortManagement.Services;

public static class JsonReader
{
    public static List<Dictionary<string, JsonElement>> Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл {path} не знайдено!");

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json)
               ?? new List<Dictionary<string, JsonElement>>();
    }
}
