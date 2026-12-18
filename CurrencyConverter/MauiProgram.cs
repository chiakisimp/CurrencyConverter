using Microsoft.Extensions.Logging;
using CurrencyConverter.Core.Services;
using CurrencyConverter.Core.ViewModels;
using CurrencyConverter.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyConverter
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder.Services.AddSingleton<ICurrencyApiClient>(sp =>
            {
                var httpClient = new HttpClient
                {
                    BaseAddress = new Uri("http://localhost:5000/")
                };

                return new CurrencyApiClient(httpClient);
            });

            builder.Services.AddSingleton<IAppStateStore, JsonAppStateStore>();
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<MainPage>();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
