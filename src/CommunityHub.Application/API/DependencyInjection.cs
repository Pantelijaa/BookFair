using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Mappers;


namespace CommunityHub.Application.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection ConfigureApplicationModule(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(RegisterBuildingProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(RegisterDistrictProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(CitizenProfile).Assembly));
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(DistrictAccessRequestProfile).Assembly));

            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IBuildingService, BuildingService>();
            services.AddTransient<ICountryService, CountryService>();
            services.AddTransient<INeighborhoodService, NeighborhoodService>();
            services.AddTransient<IDistrictService, DistrictService>();
            services.AddTransient<ICitizenService, CitizenService>();
            services.AddTransient<IDistrictAccessRequestService, DistrictAccessRequestService>();

            services.AddTransient<UserDbRepository>();
            services.AddTransient<AddressDbRepository>();
            services.AddTransient<FloorDbRepository>();
            services.AddTransient<ApartmentDbRepository>();
            services.AddTransient<BuildingImageDbRepository>();
            services.AddTransient<NeighborhoodDbRepository>();
            services.AddTransient<BuildingDbRepository>();
            services.AddTransient<CountryDbRepository>();
            services.AddTransient<CityDbRepository>();
            services.AddTransient<BuildingAccessRequestDbRepository>();
            services.AddTransient<BuildingMembershipDbRepository>();
            services.AddTransient<DistrictDbRepository>();
            services.AddTransient<DistrictImageDbRepository>();
            services.AddTransient<StreetDbRepository>();
            services.AddTransient<CitizenDbRepository>();
            services.AddTransient<DistrictAccessRequestDbRepository>();
            services.AddTransient<DistrictMembershipDbRepository>();

            services.AddScoped<IUnitOfWork, BaseUnitOfWork>();

            return services;
        }
    }
}
