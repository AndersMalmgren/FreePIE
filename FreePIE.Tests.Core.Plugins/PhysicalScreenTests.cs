using FreePIE.Core.Plugins;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FreePIE.Tests.Core.Plugins
{
    [TestClass]
    public class PhysicalScreenTests
    {
        [TestMethod]
        public void Every_pixel_maps_back_to_itself_when_windows_truncates()
        {
            foreach (var size in new[] { 1, 800, 1920, 2560, 3840, 7680 })
            {
                for (var pixel = 0; pixel < size; pixel++)
                {
                    var absolute = PhysicalScreen.ToAbsolute(pixel, 0, size);

                    Assert.AreEqual(pixel, (int)((long)absolute * size / 65536), "size {0}", size);
                }
            }
        }

        [TestMethod]
        public void Edges_map_to_the_ends_of_the_absolute_range()
        {
            Assert.AreEqual(0, PhysicalScreen.ToAbsolute(0, 0, 1920));
            Assert.IsTrue(PhysicalScreen.ToAbsolute(1919, 0, 1920) <= 65535);
        }

        [TestMethod]
        public void Pixels_are_relative_to_the_left_edge_of_the_virtual_screen()
        {
            Assert.AreEqual(0, PhysicalScreen.ToAbsolute(-1920, -1920, 3840));
            Assert.AreEqual(PhysicalScreen.ToAbsolute(1920, 0, 3840), PhysicalScreen.ToAbsolute(0, -1920, 3840));
        }

        [TestMethod]
        public void Pixels_outside_the_virtual_screen_are_clamped()
        {
            Assert.AreEqual(PhysicalScreen.ToAbsolute(0, 0, 1920), PhysicalScreen.ToAbsolute(-100, 0, 1920));
            Assert.AreEqual(PhysicalScreen.ToAbsolute(1919, 0, 1920), PhysicalScreen.ToAbsolute(5000, 0, 1920));
        }
    }
}
