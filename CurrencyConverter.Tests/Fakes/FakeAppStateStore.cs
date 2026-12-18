using CurrencyConverter.Core.Services;

namespace CurrencyConverter.Tests.Fakes;

public class FakeAppStateStore : IAppStateStore
{
    public AppState? State { get; set; }

    public AppState? Load()
    {
        return State;
    }

    public void Save(AppState state)
    {
        State = state;
    }
}
