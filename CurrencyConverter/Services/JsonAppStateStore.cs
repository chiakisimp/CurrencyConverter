using System.Text.Json;
using CurrencyConverter.Core.Services;

namespace CurrencyConverter.Services;

public class JsonAppStateStore : IAppStateStore
{
    private readonly string _filePath;

    public JsonAppStateStore()
    {
        _filePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "appstate.json");
    }

    public AppState? Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return null;

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<AppState>(json);
        }
        catch
        {
            return null;
        }
    }

    public void Save(AppState state)
    {
        string json = JsonSerializer.Serialize(state);

        File.WriteAllText(_filePath, json);
    }
}