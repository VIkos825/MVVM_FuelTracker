using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MVVM_FuelTracker.Data;
using MVVM_FuelTracker.Services;
using MVVM_FuelTracker.ViewModels;
using MVVM_FuelTracker.Views;
using System;
using System.Windows;

namespace MVVM_FuelTracker
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
       private IServiceProvider _services = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var container = new ServiceCollection();
            ConfigureServices(container);
            _services = container.BuildServiceProvider();

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            var window = _services.GetRequiredService<MainWindow>();
            window.DataContext = _services.GetRequiredService<MainViewModel>();
            window.Show();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=FuelTrackerDb;" +
                    "Trusted_Connection=True;TrustServerCertificate=True;"));

            services.AddSingleton<IRefuelRepository, RefuelRepository>();
            services.AddSingleton<IDialogService, WpfDialogService>();
            services.AddSingleton<INavigatoinService, NavigationService>();

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<RecordListViewModel>();
            services.AddTransient<RecordAddViewModel>();
            services.AddTransient<RecordEditViewModel>();

            services.AddSingleton<MainWindow>();
        }
    }

}
