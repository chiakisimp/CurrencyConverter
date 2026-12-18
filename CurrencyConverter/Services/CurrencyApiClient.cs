using System.Net.Http.Json;
using CurrencyConverter.Core.Models;
using CurrencyConverter.Core.Services;

namespace CurrencyConverter.Services;

public class CurrencyApiClient : ICurrencyApiClient
{
    private readonly HttpClient _httpClient;

    public CurrencyApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CbrDailyResponse> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(
            $"api/currency?date={date:yyyy-MM-dd}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<CbrDailyResponse>(
                cancellationToken: cancellationToken);

        return result ?? throw new Exception(
            "Сервер вернул пустой ответ.");
    }
}
