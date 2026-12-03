using FreePIE.Core.Services;
using Ninject;
using NSubstitute;

namespace FreePIE.Tests.Test
{
    public abstract class TestBase
    {
        private readonly StandardKernel kernel;

        public TestBase()
        {
            kernel = new StandardKernel();
            ServiceBootstrapper.AddCustomBindings(kernel);
        }

        protected T Get<T>()
        {
            return kernel.TryGet<T>();
        }

        protected T Stub<T>() where T : class
        {
            var instance = Substitute.For<T>();
            kernel.Bind<T>().ToConstant(instance);
            return instance;
        }

        protected void Register<T>(T instance)
        {
            kernel.Bind<T>().ToConstant(instance);
        }


    }
}
