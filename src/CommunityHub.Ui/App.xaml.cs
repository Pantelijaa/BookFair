using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Views;
using CommunityHub.Application.API;
using Microsoft.Extensions.Logging;

namespace CommunityHub.Ui
{
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            RegisterModules(services);
            ServiceProvider = services.BuildServiceProvider();

        }

        private void RegisterModules(ServiceCollection services)
        {
            services.AddLogging();

            services.AddTransient<LogInForm>();

            services.AddTransient<Views.Citizen.ProfileWindow>();
            services.AddTransient<Views.Citizen.Pages.DistrictSearchPage>();
            services.AddTransient<Views.Citizen.Pages.MyRequestsPage>();

            services.AddTransient<Views.Coordinator.Pages.AddDistrictPage>();
            services.AddTransient<Views.Coordinator.Pages.ProfilePage>();
            services.AddTransient<Views.Coordinator.Pages.RequestManagmentPage>();

            services.AddTransient<Views.Resident.ProfileWindow>();
            services.AddTransient<Views.Resident.HomeWindow>();
            services.AddTransient<Views.Resident.Pages.BuildingSearchPage>();
            services.AddTransient<Views.Resident.Pages.MyRequestsPage>();

            services.AddTransient<Views.Servicer.ProfileWindow>();
            services.AddTransient<Views.Servicer.ServiceRegistrationWindow>();
            services.AddTransient<Views.Servicer.ForumListWindow>();
            services.AddTransient<Views.Servicer.ForumDetailsWindow>();
            services.AddTransient<Views.Servicer.CreateForumWindow>();

            services.AddTransient<Views.Manager.HomeWindow>();
            services.AddTransient<Views.Manager.Pages.ProfilePage>();
            services.AddTransient<Views.Manager.Pages.AddBuildingPage>();
            services.AddTransient<Views.Manager.Pages.ManageAccessRequestsPage>();

            services.AddTransient<ViewModels.Manager.AddBuildingViewModel>();
            services.AddTransient<ViewModels.Manager.ManageAccessRequestsViewModel>();

            services.ConfigureApplicationModule();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(ServiceProvider);
            loginForm.Show();
        }
    }
}