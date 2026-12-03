using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FreePIE.Tests.Core
{
    [TestClass]
    public class IronPythonTest
    {
        // Fails with the IronPython package on .NET 9 and later, the patched build in Lib/IronPython is needed
        [TestMethod]
        public void Scripts_can_define_classes()
        {
            var engine = IronPython.Hosting.Python.CreateEngine();
            var scope = engine.CreateScope();

            engine.Execute(string.Join(Environment.NewLine,
                "class A(object):",
                "    def __init__(self):",
                "        self.v = 5",
                "v = A().v"), scope);

            Assert.AreEqual(5, scope.GetVariable<int>("v"));
        }
    }
}
