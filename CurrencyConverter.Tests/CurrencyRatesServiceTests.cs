using System.Net;
using System.Text;
using System.Text.Json;
using CurrencyConverter.API.Services;
using CurrencyConverter.Core.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CurrencyConverter.Tests;

public class CurrencyRatesServiceTests
{
    [Fact]
    public async Task GetRatesAsync_WhenRequestedDateHasNoRates_FindsPreviousDate()
    {
        var requestedDate = new DateOnly(2025, 5, 12);
        var foundDate = requestedDate.AddDays(-1);

        var handler = new FakeHttpMessageHandler(request =>
        {
            if (request.RequestUri!.AbsolutePath.Contains("2025/05/12"))
                return new HttpResponseMessage(HttpStatusCode.NotFound);

            return CreateSuccessResponse(foundDate);
        });

        var service = CreateService(handler);

        var result = await service.GetRatesAsync(requestedDate);

        Assert.NotNull(result);
        Assert.Equal(foundDate.ToDateTime(TimeOnly.MinValue), result.Date);
        Assert.Equal(2, handler.RequestCount);
    }

    [Fact]
    public async Task GetRatesAsync_WhenNoRatesFound_ReturnsNull()
    {
        var handler = new FakeHttpMessageHandler(
            _ => new HttpResponseMessage(HttpStatusCode.NotFound));

        var service = CreateService(handler);

        var result = await service.GetRatesAsync(
            new DateOnly(2025, 5, 12));

        Assert.Null(result);
        Assert.Equal(366, handler.RequestCount);
    }

    [Fact]
    public async Task GetRatesAsync_WhenCalledTwice_UsesCache()
    {
        var requestedDate = new DateOnly(2025, 5, 12);

        var handler = new FakeHttpMessageHandler(
            _ => CreateSuccessResponse(requestedDate));

        var service = CreateService(handler);

        var firstResult = await service.GetRatesAsync(requestedDate);
        var secondResult = await service.GetRatesAsync(requestedDate);

        Assert.NotNull(firstResult);
        Assert.NotNull(secondResult);
        Assert.Equal(1, handler.RequestCount);
    }

    [Fact]
    public async Task GetRatesAsync_ReturnsActualFoundDate()
    {
        var requestedDate = new DateOnly(2025, 5, 12);
        var actualDate = new DateOnly(2025, 5, 9);

        var handler = new FakeHttpMessageHandler(
            _ => CreateSuccessResponse(actualDate));

        var service = CreateService(handler);

        var result = await service.GetRatesAsync(requestedDate);

        Assert.NotNull(result);
        Assert.Equal(
            actualDate.ToDateTime(TimeOnly.MinValue),
            result.Date);
    }

    private static CurrencyRatesService CreateService(
        HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://test.local/")
        };

        var cache = new MemoryCache(new MemoryCacheOptions());

        return new CurrencyRatesService(httpClient, cache);
    }

    private static HttpResponseMessage CreateSuccessResponse(
        DateOnly date)
    {
        var response = new CbrDailyResponse
        {
            Date = date.ToDateTime(TimeOnly.MinValue),
            PreviousDate = date.AddDays(-1).ToDateTime(TimeOnly.MinValue),
            Valute = new Dictionary<string, Currency>
            {
                ["USD"] = new Currency
                {
                    CharCode = "USD",
                    Name = "Доллар США",
                    Nominal = 1,
                    Value = 80m
                }
            }
        };

        var json = JsonSerializer.Serialize(response);

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json")
        };
    }

    private sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public int RequestCount { get; private set; }

        public FakeHttpMessageHandler(
            Func<HttpRequestMessage, HttpResponseMessage> handler)
        {
            _handler = handler;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestCount++;

            return Task.FromResult(_handler(request));
        }
    }
}
