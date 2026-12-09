using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PracticaFinanzas.Data;
using PracticaFinanzas.MVVM.ViewModels;
using PracticaFinanzas.MVVM.Views;
using PracticaFinanzas.Repositories;
using SQLITEDemo;

namespace PracticaFinanzas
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // efcore
            builder.Services.AddDbContextFactory<AppDbContext>(o => o.UseSqlite(Constants.ConnectionString));

            // repositorios
            builder.Services.AddSingleton<TransaccionRepository>();

            // VMs y Views (?)
            builder.Services.AddTransient<TransaccionViewModel>();
            builder.Services.AddTransient<MainPage>();

            // antes de devolver builder inicializamos la BD
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
                using var dbContext = factory.CreateDbContext();
                dbContext.InitializeDatabase();
            }

            return app;
        }
    }
}
