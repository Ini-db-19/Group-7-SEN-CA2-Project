using System.Text.Json;
using CurrencyApp.Models;

namespace CurrencyApp.Storage;

public class JsonStorage
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "history.json");

    public void SaveRecord(ConversionRecord record)
    {
        List<ConversionRecord> list = LoadHistory();

        list.Add(record);

        string json = JsonSerializer.Serialize(list, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }

    public List<ConversionRecord> LoadHistory()
    {
        if (!File.Exists(_filePath))
        {
            return new List<ConversionRecord>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<ConversionRecord>();
            }

            List<ConversionRecord>? list = JsonSerializer.Deserialize<List<ConversionRecord>>(json);

            if (list == null)
            {
                return new List<ConversionRecord>();
            }

            return list;
        }
        catch (JsonException)
        {
            return new List<ConversionRecord>();
        }
    }

    public void ClearHistory()
    {
        string json = JsonSerializer.Serialize(new List<ConversionRecord>(), new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }
}