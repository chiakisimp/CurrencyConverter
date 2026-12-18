
using System.Text.Json.Serialization;

namespace CurrencyConverter.Core.Models;

public class Currency
{
    [JsonPropertyName("ID")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("NumCode")]
    public string NumCode { get; set; } = string.Empty;

    [JsonPropertyName("CharCode")]
    public string CharCode { get; set; } = string.Empty;

    [JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("Nominal")]
    public int Nominal { get; set; } = 1;

    [JsonPropertyName("Value")]
    public decimal Value { get; set; }

    [JsonIgnore]
    public decimal Rate => Nominal == 0 ? 0 : Value / Nominal;

    [JsonIgnore]
    public string DisplayName => $"{Name} ({CharCode})";
}
