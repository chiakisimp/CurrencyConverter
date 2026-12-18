using CurrencyConverter.Core.Models;

namespace CurrencyConverter.Core.Services;

public interface ICurrencyApiClient
{
    Task<CbrDailyResponse> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);
}
