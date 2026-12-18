using CurrencyConverter.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly ICurrencyRatesService _currencyService;

    public CurrencyController(
        ICurrencyRatesService currencyService)
    {
        _currencyService = currencyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRates(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        DateOnly requestedDate = date ?? DateOnly.FromDateTime(DateTime.Today);

        if (requestedDate > DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Нельзя выбрать будущую дату.");

        var result = await _currencyService.GetRatesAsync(
            requestedDate,
            cancellationToken);

        if (result == null)
            return NotFound("Курс валют не найден.");

        return Ok(result);
    }
}
