using CurrencyConverter.Core.Models;

namespace CurrencyConverter.Core.Services;

public class AppState
{
    public DateTime SelectedDate { get; set; } = DateTime.Today;

    public decimal AmountFrom { get; set; } = 1;

    public decimal AmountTo { get; set; }

    public string? SelectedCurrencyFromCode { get; set; }

    public string? SelectedCurrencyToCode { get; set; }

    public string FoundDate { get; set; } = string.Empty;

    public List<Currency> Currencies { get; set; } = new();
}