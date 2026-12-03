using System;
using System.Threading;
using FreePIE.Core.Contracts;
using FreePIE.Core.Plugins.Zeiss;

namespace FreePIE.Core.Plugins
{
    [GlobalType(Type = typeof(ZeissGlobal))]
    public class ZeissPlugin : Plugin
    {
        private const string SdkDll = "Tracker.dll";

        private bool running;
        private bool newData;

        public override object CreateGlobal()
        {
            return new ZeissGlobal(this);
        }

        public override Action Start()
        {
            NativeSdk.EnsureAvailable(SdkDll, FriendlyName);

            int error;
            var result = Api.Init(out error);
            if (!result)
            {
                throw new Exception(string.Format("Error while initializing tracker: {0}", Api.GetError(error)));
            }

            return BackgroundWorker;
        }

        public override void Stop()
        {
            running = false;
            if (NativeSdk.IsAvailable(SdkDll))
                Api.Release();
        }

        public override void DoBeforeNextExecute()
        {
            if (newData)
            {
                OnUpdate();
                newData = false;
            }
        }

        private void BackgroundWorker()
        {
            running = true;
            OnStarted(this, new EventArgs());

            while (running)
            {
                if (!(Api.WaitNextFrame())) Thread.Sleep(10);
                
                var frame = new Frame();
                var euler = new Euler();
                var cinemizerRot = new Quat(); 
                var cinemizerEuler = new Euler(); 

                if (Api.GetFrame(ref frame))
                {
                    Api.QuatGetEuler(ref euler, frame.Rot);
                    Api.RotateTrackerToCinemizer(ref cinemizerRot, frame.Rot); 
                    Api.QuatGetEuler(ref cinemizerEuler, cinemizerRot); 
                    
                    Euler = cinemizerEuler; 

                    newData = true;
                }
            }
        }

        public Euler Euler { get; private set; }

        public override string FriendlyName
        {
            get { return "Zeiss"; }
        }
    }

    [Global(Name = "cinemizer")]
    [Documentation("Head tracking from Zeiss Cinemizer OLED video glasses with the head tracker, not supported in 64-bit FreePIE")]
    [Deprecated]
    public class ZeissGlobal : UpdateblePluginGlobal<ZeissPlugin>
    {
        public ZeissGlobal(ZeissPlugin plugin) : base(plugin){}

        [Documentation("Head yaw")]
        public float yaw { get { return plugin.Euler.Yaw; } }
        [Documentation("Head pitch")]
        public float pitch { get { return plugin.Euler.Pitch; } }
        [Documentation("Head roll")]
        public float roll { get { return plugin.Euler.Roll; } }
    }
}
