using Microsoft.Extensions.Logging;
using MoneyManager_2.Services;
using MoneyManager_2.ViewModel;
using MoneyManager_2.Views;
using CommunityToolkit.Maui;

namespace MoneyManager_2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();

            // ✅ REGISTER PopUp Service 
            builder.UseMauiApp<App>().UseMauiCommunityToolkit();

            // ✅ REGISTER SERVICES
            builder.Services.AddSingleton<TransactionApiService>();
            builder.Services.AddSingleton<ICategoryService, CategoryService>();
            builder.Services.AddSingleton<IAccountService, AccountService>();            

            // ✅ REGISTER VIEWMODELS (Transient)
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<TransactionViewModel>();
           
            // ✅ REGISTER PAGES (Transient)
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddTransactionPage>();


            builder.Services.AddHttpClient("MoneyManagerApi", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7038/");
            });
#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}