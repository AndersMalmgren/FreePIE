using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FreePIE.Core.Contracts;
using FreePIE.Core.Plugins.OculusVR;

namespace FreePIE.Core.Plugins
{
    [GlobalType(Type = typeof(OculusGlobal))]
    public class OculusPlugin : Plugin
    {
        private const string SdkDll = "OVRFreePIE.dll";

        public override object CreateGlobal()
        {
            return new OculusGlobal(this);
        }

        public override string FriendlyName
        {
            get { return "Oculus VR"; }
        }

        public override bool GetProperty(int index, IPluginProperty property)
        {
            return false;
        }

        public override bool SetProperties(Dictionary<string, object> properties)
        {
            return true;
        }

        public override Action Start()
        {
            NativeSdk.EnsureAvailable(SdkDll, FriendlyName);

            if (!Api.Init())
                throw new Exception("Oculus VR SDK failed to init");

            return null;
        }

        public override void Stop()
        {
            if (NativeSdk.IsAvailable(SdkDll))
                Api.Dispose();
        }

        public override void DoBeforeNextExecute()
        {
            Data = Api.Read();
            OnUpdate();
        }

        public void Center()
        {
            Api.Center();
        }

        public OculusVr6Dof Data
        {
            get; private set;
        }
    }

    [Global(Name = "oculusVR")]
    [Documentation("Head tracking from an Oculus Rift DK1 or DK2, not supported in 64-bit FreePIE")]
    [Deprecated]
    public class OculusGlobal : UpdateblePluginGlobal<OculusPlugin>
    {
        public OculusGlobal(OculusPlugin plugin) : base(plugin){}

        [Documentation("Head yaw in radians")]
        public float yaw { get { return plugin.Data.Yaw; } }
        [Documentation("Head pitch in radians")]
        public float pitch { get { return plugin.Data.Pitch; } }
        [Documentation("Head roll in radians")]
        public float roll { get { return plugin.Data.Roll; } }

        [Documentation("Head x position in meters (DK2)")]
        public float x { get { return plugin.Data.X; } }
        [Documentation("Head y position in meters (DK2)")]
        public float y { get { return plugin.Data.Y; } }
        [Documentation("Head z position in meters (DK2)")]
        public float z { get { return plugin.Data.Z; } }

        [Documentation("Resets the orientation so the current direction is forward")]
        public void center()
        {
            plugin.Center();
        }
    }
}
