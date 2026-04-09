using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Service;
using CommunityHub.Application.Database.UnitOfWork;
using CommunityHub.Ui.Views;

namespace CommunityHub.Ui
{
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

        }

        private void ConfigureServices(ServiceCollection services)
        {
            services.AddTransient<LogInForm>();
            services.AddTransient<Views.Citizen.ProfileWindow>();
            services.AddTransient<Views.Coordinator.ProfileWindow>();
            services.AddTransient<Views.Resident.ProfileWindow>();
            services.AddTransient<Views.Servicer.ProfileWindow>();
            services.AddTransient<Views.Manager.Pages.AddBuildingPage>();

            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IBuildingService, BuildingService>();

            services.AddTransient<UserUnitOfWork>();
            services.AddTransient<BuildingUnitOfWork>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(ServiceProvider);
            loginForm.Show();
        }
    }
}