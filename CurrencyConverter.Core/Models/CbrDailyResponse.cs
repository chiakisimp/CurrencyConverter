using System.Text.Json.Serialization;

namespace CurrencyConverter.Core.Models;

public class CbrDailyResponse
{
    [JsonPropertyName("Date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("PreviousDate")]
    public DateTime PreviousDate { get; set; }

    [JsonPropertyName("Valute")]
    public Dictionary<string, Currency> Valute { get; set; } = new();
}
