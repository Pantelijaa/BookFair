using Castle.DynamicProxy;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Application.Infrastructure.Interceptor
{
    public static class ProxiedServiceExtensions
    {
        public static IServiceCollection AddProxiedTransient<TInterface, TImplementation>(this IServiceCollection services)
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddTransient<TImplementation>();
            services.AddTransient(typeof(TInterface), provider =>
            {
                var proxyGenerator = provider.GetRequiredService<ProxyGenerator>();
                var implementation = provider.GetRequiredService<TImplementation>();
                var interceptors = provider.GetRequiredService<TransactionInterceptor>();
                return proxyGenerator.CreateInterfaceProxyWithTarget(typeof(TInterface), implementation, interceptors);
            });

            return services;
        }
    }
}
