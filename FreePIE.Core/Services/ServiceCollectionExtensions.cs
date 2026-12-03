using System;
using Microsoft.Extensions.DependencyInjection;

namespace FreePIE.Core.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFactory<T>(this IServiceCollection services) where T : class
        {
            return services.AddTransient<Func<T>>(provider => () => provider.GetRequiredService<T>());
        }

        // For types that are only known at runtime and not registered, such as plugins and script helpers
        public static IServiceCollection AddTypeFactory<T>(this IServiceCollection services) where T : class
        {
            return services.AddTransient<Func<Type, T>>(provider => type => (T)ActivatorUtilities.CreateInstance(provider, type));
        }
    }
}
