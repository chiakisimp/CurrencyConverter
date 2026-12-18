using CurrencyConverter.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<ICurrencyRatesService, CurrencyRatesService>(
    client =>
    {
        client.BaseAddress =
            new Uri("https://www.cbr-xml-daily.ru/");

        client.Timeout = TimeSpan.FromSeconds(15);
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run("http://0.0.0.0:5000");
