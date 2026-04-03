using BankingApp.Services;
using BankingApp.Converters;
using Microsoft.Extensions.DependencyInjection;

namespace BankingApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IDataService, DataService>();


            builder.Services.AddTransient<MainPage>();

            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<TransferPage>();
            builder.Services.AddTransient<PaymentPage>();
            builder.Services.AddTransient<AnalyticsPage>();


            builder.Services.AddSingleton<AmountToColorConverter>();
            builder.Services.AddSingleton<CardNumberConverter>();
            builder.Services.AddSingleton<PercentageConverter>();

            return builder.Build();
        }
    }
}
