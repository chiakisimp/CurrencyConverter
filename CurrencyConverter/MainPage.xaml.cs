using CurrencyConverter.Core.ViewModels;

namespace CurrencyConverter;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.Currencies.Count == 0)
            await _viewModel.LoadRatesAsync();
    }
}
