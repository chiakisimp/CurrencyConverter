using CurrencyConverter.Core.Models;
using CurrencyConverter.Core.Services;
using CurrencyConverter.Core.ViewModels;
using CurrencyConverter.Tests.Fakes;

namespace CurrencyConverter.Tests;

public class MainViewModelTests
{
    private static MainViewModel CreateViewModel(
        FakeAppStateStore? store = null)
    {
        return new MainViewModel(
            new FakeCurrencyApiClient(),
            store ?? new FakeAppStateStore());
    }

    [Fact]
    public async Task LoadRatesAsync_LoadsCurrencies()
    {
        var vm = CreateViewModel();

        await vm.LoadRatesAsync();

        Assert.NotEmpty(vm.Currencies);
        Assert.Contains(vm.Currencies, x => x.CharCode == "USD");
        Assert.Contains(vm.Currencies, x => x.CharCode == "EUR");
        Assert.Contains(vm.Currencies, x => x.CharCode == "RUB");
    }

    [Fact]
    public async Task Convert_RubToUsd_ReturnsCorrectValue()
    {
        var vm = CreateViewModel();

        await vm.LoadRatesAsync();

        vm.SelectedCurrencyFrom =
            vm.Currencies.First(x => x.CharCode == "RUB");

        vm.SelectedCurrencyTo =
            vm.Currencies.First(x => x.CharCode == "USD");

        vm.AmountFrom = 100m;

        Assert.Equal(50m, vm.AmountTo);
    }

    [Fact]
    public async Task Convert_UsdToEur_ReturnsCorrectValue()
    {
        var vm = CreateViewModel();

        await vm.LoadRatesAsync();

        vm.SelectedCurrencyFrom =
            vm.Currencies.First(x => x.CharCode == "USD");

        vm.SelectedCurrencyTo =
            vm.Currencies.First(x => x.CharCode == "EUR");

        vm.AmountFrom = 100m;

        Assert.Equal(50m, vm.AmountTo);
    }

    [Fact]
    public async Task ChangeAmountTo_RecalculatesAmountFrom()
    {
        var vm = CreateViewModel();

        await vm.LoadRatesAsync();

        vm.SelectedCurrencyFrom =
            vm.Currencies.First(x => x.CharCode == "USD");

        vm.SelectedCurrencyTo =
            vm.Currencies.First(x => x.CharCode == "EUR");

        vm.AmountTo = 25m;

        Assert.Equal(50m, vm.AmountFrom);
    }

    [Fact]
    public async Task ChangeAmountFrom_RecalculatesAmountTo()
    {
        var vm = CreateViewModel();

        await vm.LoadRatesAsync();

        vm.SelectedCurrencyFrom =
            vm.Currencies.First(x => x.CharCode == "USD");

        vm.SelectedCurrencyTo =
            vm.Currencies.First(x => x.CharCode == "EUR");

        vm.AmountFrom = 100m;

        Assert.Equal(50m, vm.AmountTo);
    }

    [Fact]
    public async Task LoadRatesAsync_SavesApplicationState()
    {
        var store = new FakeAppStateStore();
        var vm = CreateViewModel(store);

        await vm.LoadRatesAsync();

        Assert.NotNull(store.State);
        Assert.NotEmpty(store.State!.Currencies);
        Assert.Equal(
            vm.SelectedCurrencyFrom?.CharCode,
            store.State.SelectedCurrencyFromCode);
        Assert.Equal(
            vm.SelectedCurrencyTo?.CharCode,
            store.State.SelectedCurrencyToCode);
    }

    [Fact]
    public void Constructor_RestoresSavedState()
    {
        var currencies = new List<Currency>
        {
            new()
            {
                CharCode = "RUB",
                Name = "Российский рубль",
                Nominal = 1,
                Value = 1m
            },
            new()
            {
                CharCode = "USD",
                Name = "Доллар США",
                Nominal = 1,
                Value = 2m
            }
        };

        var date = new DateTime(2025, 5, 10);

        var store = new FakeAppStateStore
        {
            State = new AppState
            {
                SelectedDate = date,
                AmountFrom = 100m,
                AmountTo = 50m,
                SelectedCurrencyFromCode = "RUB",
                SelectedCurrencyToCode = "USD",
                Currencies = currencies
            }
        };

        var vm = CreateViewModel(store);

        Assert.Equal(date, vm.SelectedDate);
        Assert.Equal(100m, vm.AmountFrom);
        Assert.Equal(50m, vm.AmountTo);
        Assert.Equal("RUB", vm.SelectedCurrencyFrom?.CharCode);
        Assert.Equal("USD", vm.SelectedCurrencyTo?.CharCode);
    }
}
