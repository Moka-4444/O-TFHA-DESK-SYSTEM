using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using OtfhaLoanSystem.Services;
using OtfhaLoanSystem.Services.Interfaces;
using OtfhaLoanSystem.Stores;
using OtfhaLoanSystem.ViewModels;
using OtfhaLoanSystem.ViewModels.Admin;
using OtfhaLoanSystem.ViewModels.Shared;

namespace OtfhaLoanSystem
{
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }

        public App()
        {
            Services = ConfigureServices();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Services
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<UserStore>();

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<SidebarViewModel>();
            services.AddTransient<AdminDashboardViewModel>();

            return services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainViewModel = Services.GetRequiredService<MainViewModel>();
            
            // Initialize NavigationService with MainViewModel
            var navService = (NavigationService)Services.GetRequiredService<INavigationService>();
            navService.SetMainViewModel(mainViewModel);

            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
            mainWindow.Show();
        }
    }
}
