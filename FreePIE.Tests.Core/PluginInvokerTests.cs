using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FreePIE.Core.Common;
using FreePIE.Core.Contracts;
using FreePIE.Core.Model;
using FreePIE.Core.Persistence;
using FreePIE.Core.Persistence.Paths;
using FreePIE.Core.Plugins;
using FreePIE.Tests.Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace FreePIE.Tests.Core
{
    public abstract class PluginInvokerTest : TestBase
    {
        protected void StubDllAndSettings()
        {
            var settings = new Settings();
            var settingsManager = Stub<ISettingsManager>();
            settingsManager.Settings.Returns(settings);
            settingsManager.GetPluginSettings(Arg.Any<IPlugin>())
                .Returns(call => settings.PluginSettings.Single(ps => ps.PluginType == call.Arg<IPlugin>().GetType().FullName));

            var path = typeof(TestBase).Assembly.Location;
            path = Path.GetDirectoryName(path);
            Stub<IPaths>().GetApplicationPath(Arg.Any<string>()).Returns(path);

            var dlls = Directory.GetFiles(path, "*plugins.dll");
            Stub<IFileSystem>().GetFiles(Arg.Any<string>(), Arg.Any<string>()).Returns(dlls);
        }
    }


    [TestClass]
    public class When_listing_all_core_plugin_types : PluginInvokerTest
    {
        private IEnumerable<Type> plugins;

        [TestInitialize]
        public void Context()
        {
            StubDllAndSettings();
            var pluginInvoker = Get<PluginInvoker>();
            plugins = pluginInvoker.ListAllPluginTypes();
        }

        [TestMethod]
        public void It_finds_all_core_plugin_types()
        {
            Assert.IsTrue(plugins.Any());
        }
    }

    [TestClass]
    public class When_finding_and_invoking_all_plugins : PluginInvokerTest
    {
        private IEnumerable<Type> pluginTypes;
        private IEnumerable<IPlugin> plugins;

        [TestInitialize]
        public void Context()
        {
            StubDllAndSettings();
            var pluginInvoker = Get<PluginInvoker>();
            pluginTypes = pluginInvoker.ListAllPluginTypes();

            // Plugins expect their properties to have been initialized with default values, which is done when the settings are loaded
            pluginInvoker.PopulatePluginSettings();
            plugins = pluginInvoker.InvokeAndConfigurePlugins(pluginTypes);
        }

        [TestMethod]
        public void It_finds_and_invokes_all_core_plugins()
        {
            Assert.IsTrue(plugins.Any());
            CollectionAssert.AreEqual(pluginTypes.ToList(), plugins.Select(p => p.GetType()).ToList());
        }
    }
}
