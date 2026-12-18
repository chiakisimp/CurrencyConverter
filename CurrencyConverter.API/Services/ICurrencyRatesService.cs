using CurrencyConverter.Core.Models;

namespace CurrencyConverter.API.Services;

public interface ICurrencyRatesService
{
    Task<CbrDailyResponse?> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);
}
