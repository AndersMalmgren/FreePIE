using System;
using System.Collections.Generic;
using System.Linq;
using FreePIE.Core.Contracts;
using FreePIE.Core.Model.Events;
using FreePIE.Core.Plugins;
using FreePIE.Core.ScriptEngine;
using FreePIE.Core.ScriptEngine.Python;
using FreePIE.Tests.Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace FreePIE.Tests.Core
{
    [TestClass]
    public class DeprecatedWarningsTest : TestBase
    {
        private IScriptParser parser;

        [TestInitialize]
        public void Context()
        {
            Stub<IPluginInvoker>().ListAllPluginTypes().Returns(new[] { typeof(OldDevicePlugin), typeof(MousePlugin) });

            parser = Get<PythonScriptParser>();
        }

        private IList<ScriptErrorEvent> Warnings(params string[] lines)
        {
            return parser.ListDeprecatedWarnings(string.Join(Environment.NewLine, lines), new object[] { new MouseGlobal() }).ToList();
        }

        [TestMethod]
        public void Using_a_deprecated_global_gives_a_warning_on_the_line_where_it_is_used()
        {
            var warnings = Warnings(
                "x = 1",
                "y = oldDevice.yaw");

            Assert.AreEqual(1, warnings.Count);
            Assert.AreEqual(ErrorLevel.Warning, warnings[0].Level);
            Assert.AreEqual("oldDevice marked as deprecated", warnings[0].Description);
            Assert.AreEqual(2, warnings[0].LineNumber);
        }

        [TestMethod]
        public void Deprecated_globals_in_comments_give_no_warning()
        {
            var warnings = Warnings(
                "# oldDevice.yaw",
                "mouse.x = 1");

            Assert.AreEqual(0, warnings.Count);
        }

        [TestMethod]
        public void Deprecated_members_give_a_warning_that_names_the_replacement()
        {
            var warnings = Warnings("mouse.oldX = 1");

            Assert.AreEqual(1, warnings.Count);
            Assert.AreEqual("mouse.oldX marked as deprecated, use x", warnings[0].Description);
        }

        [Global(Name = "oldDevice")]
        [Deprecated]
        private class OldDeviceGlobal
        {
            public double yaw { get; set; }
        }

        [GlobalType(Type = typeof(OldDeviceGlobal))]
        private class OldDevicePlugin
        {
        }

        [Global(Name = "mouse")]
        private class MouseGlobal
        {
            public int x { get; set; }

            [Deprecated("x")]
            public int oldX { get; set; }
        }

        [GlobalType(Type = typeof(MouseGlobal))]
        private class MousePlugin
        {
        }
    }
}
