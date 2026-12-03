using System.Runtime.InteropServices;
using FreePIE.Core.Plugins;
using FreePIE.Core.Plugins.MemoryMapping;
using FreePIE.Core.Plugins.TrackIR;
using FreePIE.Core.Plugins.Wiimote;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FreePIE.Tests.Core.Plugins
{
    // Native dlls of either bitness share these structs with FreePIE, so their layout must not depend on the bitness of FreePIE
    [TestClass]
    public class SharedMemoryLayoutTests
    {
        [TestMethod]
        public void TrackIR_data_has_the_layout_of_the_native_NPClient()
        {
            Assert.AreEqual(228, Marshal.SizeOf(typeof(FreePieTrackIRHeadposeData)));
            Assert.AreEqual(68, Marshal.SizeOf(typeof(TrackIRHeadposeData)));
            Assert.AreEqual(228, Marshal.OffsetOf(typeof(TrackIRData), "RealTrackIRData").ToInt32());
            Assert.AreEqual(304, Marshal.SizeOf(typeof(DisconnectedFreepieData)));
        }

        [TestMethod]
        public void FreeTrack_data_has_the_layout_of_FreeTrackClient()
        {
            Assert.AreEqual(92, Marshal.SizeOf(typeof(FreeTrackData)));
        }

        [TestMethod]
        public void Dolphiimote_data_has_the_layout_of_the_native_dll()
        {
            Assert.AreEqual(128, Marshal.SizeOf(typeof(DolphiimoteData)));
            Assert.AreEqual(16, Marshal.SizeOf(typeof(DolphiimoteCapabilities)));
        }
    }
}
