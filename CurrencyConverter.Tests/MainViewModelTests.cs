using CurrencyConverter.Core.ViewModels;
using CurrencyConverter.Tests.Fakes;

namespace CurrencyConverter.Tests;

public class MainViewModelTests
{
    private MainViewModel CreateViewModel()
    {
        return new MainViewModel(new FakeCurrencyApiClient());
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
}
