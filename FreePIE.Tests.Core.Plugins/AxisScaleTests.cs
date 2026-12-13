using FreePIE.Core.Plugins;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FreePIE.Tests.Core.Plugins
{
    [TestClass]
    public class AxisScaleTests
    {
        [TestMethod]
        public void The_ends_and_the_center_map_to_the_ends_and_the_center_of_the_raw_range()
        {
            Assert.AreEqual(0, AxisScale.ToRaw(-1, 0, 32768));
            Assert.AreEqual(16384, AxisScale.ToRaw(0, 0, 32768));
            Assert.AreEqual(32768, AxisScale.ToRaw(1, 0, 32768));
        }

        [TestMethod]
        public void Values_outside_minus_one_to_one_are_clamped()
        {
            Assert.AreEqual(AxisScale.ToRaw(1, 0, 32768), AxisScale.ToRaw(2.5, 0, 32768));
            Assert.AreEqual(AxisScale.ToRaw(-1, 0, 32768), AxisScale.ToRaw(-7, 0, 32768));
        }

        [TestMethod]
        public void Raw_values_normalize_to_minus_one_to_one()
        {
            Assert.AreEqual(-1, AxisScale.ToNormalized(-32767, -32767, 32767));
            Assert.AreEqual(0, AxisScale.ToNormalized(0, -32767, 32767));
            Assert.AreEqual(1, AxisScale.ToNormalized(32767, -32767, 32767));
        }

        [TestMethod]
        public void A_value_survives_the_round_trip_to_raw_and_back()
        {
            foreach (var value in new[] { -1, -0.5, -0.123, 0, 0.25, 0.999, 1 })
                Assert.AreEqual(value, AxisScale.ToNormalized(AxisScale.ToRaw(value, 1, 32768), 1, 32768), 0.0001);
        }
    }
}
