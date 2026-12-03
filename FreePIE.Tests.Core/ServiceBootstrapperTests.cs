using FreePIE.Core.ScriptEngine;
using FreePIE.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FreePIE.Tests.Core
{
    [TestClass]
    public class ServiceBootstrapperTests
    {
        [TestMethod]
        public void Every_registered_service_can_be_created()
        {
            var services = ServiceBootstrapper.Build(ServiceBootstrapper.Create());

            Assert.IsNotNull(services.GetRequiredService<IScriptEngine>());
        }
    }
}
