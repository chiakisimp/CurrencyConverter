namespace CurrencyConverter.Core.Services;

public interface IAppStateStore
{
    AppState? Load();

    void Save(AppState state);
}