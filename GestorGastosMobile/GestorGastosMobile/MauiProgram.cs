using GestorGastosMobile.Data;
using GestorGastosMobile.Views;
using Microsoft.Extensions.Logging;
using SQLitePCL;

namespace GestorGastosMobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            Batteries.Init();

            var builder = MauiApp.CreateBuilder();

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

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "gastos.db3");

            builder.Services.AddSingleton(new GastoDatabase(dbPath));

            builder.Services.AddSingleton<AppShell>();

            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<GastoFormPage>();
            builder.Services.AddTransient<GastosPage>();
            builder.Services.AddTransient<ResumenPage>();

            return builder.Build();
        }
    }
}