using FreePIE.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FreePIE.Tests.Test
{
    public abstract class TestBase
    {
        private readonly IServiceCollection services;

        public TestBase()
        {
            services = new ServiceCollection();
            ServiceBootstrapper.AddFactories(services);
        }

        // Types that are not registered are created with their dependencies taken from what the test has registered
        protected T Get<T>()
        {
            return ActivatorUtilities.GetServiceOrCreateInstance<T>(services.BuildServiceProvider());
        }

        protected T Stub<T>() where T : class
        {
            var instance = Substitute.For<T>();
            services.AddSingleton(instance);
            return instance;
        }

        protected void Register<T>(T instance) where T : class
        {
            services.AddSingleton(instance);
        }
    }
}
