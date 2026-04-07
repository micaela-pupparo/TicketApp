using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicketApp.Core;
using TicketApp.Core.Persistence;
using TicketApp.Services;
using TicketApp.ViewModels;

namespace TicketApp
{
    public partial class App : Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration(config =>
                {
                    config.SetBasePath(AppContext.BaseDirectory);
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
                    config.AddEnvironmentVariables();
                })
                .ConfigureServices((context, services) =>
                {
                    var connectionString = context.Configuration.GetConnectionString("TicketAppDb")
                        ?? "Server=.\\SQLEXPRESS;Database=TicketAppDb;Trusted_Connection=True;TrustServerCertificate=True;";

                    services.AddTicketPersistence(connectionString);
                    services.AddSingleton<IDialogService, DialogService>();
                    services.AddSingleton<MainWindowViewModel>();
                    services.AddTransient<TicketDetailViewModel>();
                    services.AddTransient<TicketFormViewModel>();
                    services.AddSingleton<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            using (var scope = _host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<TicketAppDbContext>();

                await dbContext.Database.MigrateAsync();
                await DbSeeder.SeedAsync(dbContext);
            }

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            if (mainWindow.DataContext is MainWindowViewModel mainWindowViewModel)
            {
                await mainWindowViewModel.InitializeAsync();
            }

            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();

            base.OnExit(e);
        }
    }

}
