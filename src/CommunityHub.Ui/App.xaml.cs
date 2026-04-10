using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Ui.Views;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.API.Public;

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
            services.AddTransient<ICountryService, CountryService>();
                     
            services.AddTransient<UserDbRepository>();
            services.AddTransient<AddressDbRepository>();
            services.AddTransient<FloorDbRepository>();
            services.AddTransient<ApartmentDbRepository>();
            services.AddTransient<BuildingImageDbRepository>();
            services.AddTransient<NeighborhoodDbRepository>();
            services.AddTransient<BuildingDbRepository>();
            services.AddTransient<CountryDbRepository>();
            services.AddTransient<CityDbRepository>();

            services.AddScoped<IUnitOfWork, BaseUnitOfWork>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(ServiceProvider);
            loginForm.Show();
        }
    }
}