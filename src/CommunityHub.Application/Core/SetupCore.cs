using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Core.Mappers;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Infrastructure.Interceptor;
using Castle.DynamicProxy;

namespace CommunityHub.Application.Core
{
    public static class SetupCore
    {
        public static IServiceCollection ConfigureCore(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(BuildingProfile).Assembly));

            // Interceptors
            services.AddSingleton<ProxyGenerator>();
            services.AddTransient<TransactionInterceptor>();

            // Services
            services.AddProxiedTransient<IUserService, UserService>();
            services.AddProxiedTransient<IServiceService, ServiceService>();
            services.AddProxiedTransient<IForumService, ForumService>();
            services.AddProxiedTransient<IBuildingService, BuildingService>();
            services.AddProxiedTransient<IBuildingAccessRequestService, BuildingAccessRequestService>();
            services.AddProxiedTransient<IBuildingMembershipService, BuildingMembershipService>();
            services.AddProxiedTransient<ICountryService, CountryService>();
            services.AddProxiedTransient<INeighborhoodService, NeighborhoodService>();
            services.AddProxiedTransient<IDistrictService, DistrictService>();
            services.AddProxiedTransient<IDistrictMembershipService, DistrictMembershipService>();
            services.AddProxiedTransient<ICitizenService, CitizenService>();
            services.AddProxiedTransient<IDistrictAccessRequestService, DistrictAccessRequestService>();
            services.AddProxiedTransient<ISharedRoomService, SharedRoomService>();

            return services;
        }
    }
}
