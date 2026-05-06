using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Application.Core;
using CommunityHub.Application.Infrastructure;


namespace CommunityHub.Application.API
{
    public static class StartupConfiguration
    {
        public static IServiceCollection ConfigureApplicationModule(this IServiceCollection services)
        {
            services.ConfigureCore();
            services.ConfigureInfrastructure();

            return services;
        }
    }
}
