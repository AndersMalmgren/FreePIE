using System.Runtime.InteropServices;
using FreePIE.Core.Plugins;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FreePIE.Tests.Core.Plugins
{
    [TestClass]
    public class SendInputLayoutTests
    {
        [TestMethod]
        public void INPUT_has_the_64_bit_layout_of_the_Windows_struct()
        {
            Assert.AreEqual(40, Marshal.SizeOf(typeof(MouseKeyIO.INPUT)));
            Assert.AreEqual(8, Marshal.OffsetOf(typeof(MouseKeyIO.INPUT), "mi").ToInt32());
            Assert.AreEqual(8, Marshal.OffsetOf(typeof(MouseKeyIO.INPUT), "ki").ToInt32());
        }
    }
}
