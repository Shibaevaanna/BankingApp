using BankingApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;

namespace BankingApp
{
    public partial class App : Application
    {
        public static IAuthService? AuthService { get; private set; }
        public static IDataService? DataService { get; private set; }

        public App()
        {
            InitializeComponent();


            var services = MauiProgram.CreateMauiApp().Services;

            AuthService = services.GetRequiredService<IAuthService>();
            DataService = services.GetRequiredService<IDataService>();


            var mainPage = services.GetRequiredService<MainPage>();
            MainPage = new NavigationPage(mainPage);
        }
    }
}