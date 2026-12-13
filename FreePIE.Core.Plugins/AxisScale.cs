using System;

namespace FreePIE.Core.Plugins
{
    static class AxisScale
    {
        public static double Clamp(double value)
        {
            return Math.Max(-1, Math.Min(1, value));
        }

        public static double ToNormalized(long raw, long min, long max)
        {
            return Clamp(2.0 * (raw - min) / (max - min) - 1);
        }

        public static int ToRaw(double value, long min, long max)
        {
            return (int)(min + Math.Round((Clamp(value) + 1) / 2 * (max - min)));
        }
    }
}
