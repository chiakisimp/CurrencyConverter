using System.Net;
using System.Net.Http.Json;
using CurrencyConverter.Core.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CurrencyConverter.API.Services;

public class CurrencyRatesService : ICurrencyRatesService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    public CurrencyRatesService(
        HttpClient httpClient,
        IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    public async Task<CbrDailyResponse?> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        string cacheKey = $"rates_{date:yyyyMMdd}";

        if (_cache.TryGetValue(cacheKey, out CbrDailyResponse? cached))
            return cached;

        for (int i = 0; i < 366; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            DateOnly currentDate = date.AddDays(-i);

            string url =
                $"archive/{currentDate:yyyy/MM/dd}/daily_json.js";

            using var response = await _httpClient.GetAsync(
                url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                continue;

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<CbrDailyResponse>(
                    cancellationToken: cancellationToken);

            if (result?.Valute == null || result.Valute.Count == 0)
                continue;

            _cache.Set(
                cacheKey,
                result,
                TimeSpan.FromHours(12));

            return result;
        }

        return null;
    }
}
