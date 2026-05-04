using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Core.Mappers;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core
{
    public static class SetupCore
    {
        public static IServiceCollection ConfigureCore(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(BuildingProfile).Assembly));

            // Services
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IServiceService, ServiceService>();
            services.AddTransient<IForumService, ForumService>();
            services.AddTransient<IBuildingService, BuildingService>();
            services.AddTransient<IBuildingAccessRequestService, BuildingAccessRequestService>();
            services.AddTransient<IBuildingMembershipService, BuildingMembershipService>();
            services.AddTransient<ICountryService, CountryService>();
            services.AddTransient<INeighborhoodService, NeighborhoodService>();
            services.AddTransient<IDistrictService, DistrictService>();
            services.AddTransient<IDistrictMembershipService, DistrictMembershipService>();
            services.AddTransient<ICitizenService, CitizenService>();
            services.AddTransient<IDistrictAccessRequestService, DistrictAccessRequestService>();

            return services;
        }
    }
}
