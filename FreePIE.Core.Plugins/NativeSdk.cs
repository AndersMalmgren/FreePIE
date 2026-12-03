using System;
using System.Runtime.InteropServices;

namespace FreePIE.Core.Plugins
{
    // Some device SDKs only exist as 32-bit DLLs, which 64-bit FreePIE can't load.
    // A 64-bit build of the DLL is still used if the user has one
    public static class NativeSdk
    {
        public static bool IsAvailable(string dll)
        {
            IntPtr handle;
            return NativeLibrary.TryLoad(dll, typeof(NativeSdk).Assembly, null, out handle);
        }

        public static void EnsureAvailable(string dll, string deviceName)
        {
            if (!IsAvailable(dll))
                throw new NotSupportedException(string.Format("{0} is not supported in 64-bit FreePIE, {1} could not be loaded. The device SDK only exists for 32-bit", deviceName, dll));
        }

        public static NotSupportedException NotSupported(string deviceName)
        {
            return new NotSupportedException(string.Format("{0} is not supported in 64-bit FreePIE, the device SDK only exists for 32-bit", deviceName));
        }
    }
}
