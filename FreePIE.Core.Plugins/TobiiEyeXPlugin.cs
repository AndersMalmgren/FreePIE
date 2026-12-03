using System;
using FreePIE.Core.Contracts;

namespace FreePIE.Core.Plugins
{
    // The Tobii EyeX SDK wrappers are marked 32-bit only, a 64-bit process can't load them.
    // The global is kept so scripts that use it get a clear error
    [GlobalType(Type = typeof(TobiiEyeXGlobal))]
    public class TobiiEyeXPlugin : Plugin
    {
        public override object CreateGlobal()
        {
            return new TobiiEyeXGlobal(this);
        }

        public override string FriendlyName
        {
            get { return "Tobii EyeX"; }
        }

        public override Action Start()
        {
            throw NativeSdk.NotSupported(FriendlyName);
        }
    }

    [Global(Name = "tobiiEyeX")]
    [Documentation("Gaze and eye tracking from a Tobii EyeX eye tracker, not supported in 64-bit FreePIE")]
    [Deprecated]
    public class TobiiEyeXGlobal : UpdateblePluginGlobal<TobiiEyeXPlugin>
    {
        public TobiiEyeXGlobal(TobiiEyeXPlugin plugin) : base(plugin) { }
    }
}
