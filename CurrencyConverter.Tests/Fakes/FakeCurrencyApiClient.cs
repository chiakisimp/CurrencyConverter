using CurrencyConverter.Core.Models;
using CurrencyConverter.Core.Services;

namespace CurrencyConverter.Tests.Fakes;

public class FakeCurrencyApiClient : ICurrencyApiClient
{
    public Task<CbrDailyResponse> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var result = new CbrDailyResponse
        {
            Date = date.ToDateTime(TimeOnly.MinValue),
            Valute = new Dictionary<string, Currency>
            {
                ["USD"] = new Currency
                {
                    CharCode = "USD",
                    Name = "Доллар США",
                    Nominal = 1,
                    Value = 2m
                },
                ["EUR"] = new Currency
                {
                    CharCode = "EUR",
                    Name = "Евро",
                    Nominal = 1,
                    Value = 4m
                }
            }
        };

        return Task.FromResult(result);
    }
}
