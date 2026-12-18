using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurrencyConverter.Core.Models;
using CurrencyConverter.Core.Services;
using System.Collections.ObjectModel;

namespace CurrencyConverter.Core.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ICurrencyApiClient _apiClient;
    private bool _isUpdating;

    [ObservableProperty]
    private ObservableCollection<Currency> currencies = new();

    [ObservableProperty]
    private Currency? selectedCurrencyFrom;

    [ObservableProperty]
    private Currency? selectedCurrencyTo;

    [ObservableProperty]
    private decimal amountFrom = 1;

    [ObservableProperty]
    private decimal amountTo;

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today;

    [ObservableProperty]
    private string foundDate = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public MainViewModel(ICurrencyApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        LoadRatesCommand.Execute(null);
    }

    partial void OnSelectedCurrencyFromChanged(Currency? value)
    {
        ConvertFromTo();
    }

    partial void OnSelectedCurrencyToChanged(Currency? value)
    {
        ConvertFromTo();
    }

    partial void OnAmountFromChanged(decimal value)
    {
        ConvertFromTo();
    }

    partial void OnAmountToChanged(decimal value)
    {
        ConvertToFrom();
    }

    [RelayCommand]
    public async Task LoadRatesAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            var result = await _apiClient.GetRatesAsync(
                DateOnly.FromDateTime(SelectedDate));

            var oldFrom = SelectedCurrencyFrom?.CharCode;
            var oldTo = SelectedCurrencyTo?.CharCode;

            var list = new List<Currency>
            {
                new()
                {
                    CharCode = "RUB",
                    Name = "Российский рубль",
                    Nominal = 1,
                    Value = 1
                }
            };

            list.AddRange(result.Valute.Values);

            Currencies.Clear();

            foreach (var currency in list.OrderBy(x => x.CharCode))
                Currencies.Add(currency);

            SelectedCurrencyFrom =
                Currencies.FirstOrDefault(x => x.CharCode == oldFrom)
                ?? Currencies.FirstOrDefault(x => x.CharCode == "RUB");

            SelectedCurrencyTo =
                Currencies.FirstOrDefault(x => x.CharCode == oldTo)
                ?? Currencies.FirstOrDefault(x => x.CharCode == "USD")
                ?? Currencies.FirstOrDefault(x => x.CharCode != "RUB");

            FoundDate = $"Курс на {result.Date:dd.MM.yyyy}";

            ConvertFromTo();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки курсов: {ex.Message}";
        }
    }

    private void ConvertFromTo()
    {
        if (_isUpdating ||
            SelectedCurrencyFrom == null ||
            SelectedCurrencyTo == null)
            return;

        _isUpdating = true;

        try
        {
            decimal rateFrom = SelectedCurrencyFrom.Rate;
            decimal rateTo = SelectedCurrencyTo.Rate;

            if (rateTo != 0)
                AmountTo = Math.Round(
                    AmountFrom * rateFrom / rateTo, 4);
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private void ConvertToFrom()
    {
        if (_isUpdating ||
            SelectedCurrencyFrom == null ||
            SelectedCurrencyTo == null)
            return;

        _isUpdating = true;

        try
        {
            decimal rateFrom = SelectedCurrencyFrom.Rate;
            decimal rateTo = SelectedCurrencyTo.Rate;

            if (rateFrom != 0)
                AmountFrom = Math.Round(
                    AmountTo * rateTo / rateFrom, 4);
        }
        finally
        {
            _isUpdating = false;
        }
    }
}
