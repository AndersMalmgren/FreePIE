using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using FreePIE.Core.Contracts;

namespace FreePIE.Core.Plugins {

   //==========================================================================
   //                          Vuzix (iWearDrv interface)
   //==========================================================================
   static class VuzixAPI {
   
      [DllImport("iWearDrv.dll", SetLastError = false, EntryPoint = "IWROpenTracker", CallingConvention = CallingConvention.Cdecl)]
      public static extern int IWROpenTracker();

      [DllImport("iWearDrv.dll", SetLastError = false, EntryPoint = "IWRCloseTracker", CallingConvention = CallingConvention.Cdecl)]
      public static extern void IWRCloseTracker();

      //[DllImport("iWearDrv.dll", SetLastError = false, EntryPoint = "IWRGetProductID")]
      //public static extern ushort IWRGetProductID();

      [DllImport("iWearDrv.dll", SetLastError = false, EntryPoint = "IWRGetTracking", CallingConvention = CallingConvention.Cdecl)]
      public static extern int IWRGetTracking(out int yaw, out int pitch, out int roll);

      [DllImport("iWearDrv.dll", SetLastError = false, EntryPoint = "IWRGet6DTracking", CallingConvention = CallingConvention.Cdecl)]
      public static extern int IWRGet6DTracking(out int yaw, out int pitch, out int roll, out int x, out int y, out int z);

      [DllImport("iWearDrv.dll", SetLastError = false, EntryPoint = "IWRSetFilterState", CallingConvention = CallingConvention.Cdecl)]
      public static extern void IWRSetFilterState(Boolean on);
   }

   //==========================================================================
   [GlobalEnum]
   [Documentation("Units of the Vuzix tracker angles")]
   public enum VuzixDataUnits {
      [Documentation("Raw sensor values")]
      RAW = 0,
      [Documentation("Degrees, the default")]
      DEGREES = 1,
      [Documentation("Radians")]
      RADIANS = 2
   }

   //==========================================================================
   //                          VuzixTrackerPlugin
   //==========================================================================
   [GlobalType(Type = typeof(VuzixTrackerPluginGlobal))]
   public class VuzixTrackerPlugin : Plugin {

      private const string SdkDll = "iWearDrv.dll";

      bool Sampled;
      int YawSample;
      int ContinuousYaw;
      int PitchSample;
      int RollSample;
      int XSample;
      int YSample;
      int ZSample;
       
      double DataModeScale;

      //-----------------------------------------------------------------------
      public VuzixTrackerPlugin() {
         SetDataUnits(VuzixDataUnits.DEGREES);
      }

      //----------------------------------------------------------------------- 
      public override object CreateGlobal() {
          return new VuzixTrackerPluginGlobal(this);
      }

      //-----------------------------------------------------------------------
      public override Action Start() {
         NativeSdk.EnsureAvailable(SdkDll, FriendlyName);

         // This method is called just before script starts
         int err = VuzixAPI.IWROpenTracker();
         if (err == 0) {
            // Turn on Vuzix signal filtering
            // TODO: Expose this to allow scripts to do their own filtering
            VuzixAPI.IWRSetFilterState(true); 

            // Grab a single test sample just to make sure everything is linked up properly
            SampleVuzixTracker();
            OnStarted(this, new EventArgs());
         }
         else {
            throw new Exception("Failed to connect to Vuzix Tracker");
         }

         return null;
      }

      //-----------------------------------------------------------------------
      public override void Stop() {
         if (NativeSdk.IsAvailable(SdkDll))
            VuzixAPI.IWRCloseTracker();
      }

      //-----------------------------------------------------------------------
      public override string FriendlyName {
         get { return "Vuzix"; }
      }

      //-----------------------------------------------------------------------
      public override bool GetProperty(int index, IPluginProperty property) {
         return false;
      }

      //-----------------------------------------------------------------------
      public override bool SetProperties(Dictionary<string, object> properties) {
         return true;
      }

      //-----------------------------------------------------------------------
      public override void DoBeforeNextExecute() {
         //This method will be executed each iteration of the script
         Sampled = false;
      }

      //-----------------------------------------------------------------------
      public void SetDataUnits(VuzixDataUnits mode) {
         
         switch (mode) {
            case VuzixDataUnits.RAW:
               DataModeScale = 1.0;
               break;

            case VuzixDataUnits.DEGREES:
               DataModeScale = 180.0 / 32768.0;
               break;

            case VuzixDataUnits.RADIANS:
               DataModeScale = Math.PI / 32768.0;
               break;

            default:
               DataModeScale = 1.0;
               break;
         }
      }

      public bool ContinuousYawMode { get; set; }

      //-----------------------------------------------------------------------
      void SampleVuzixTracker() {
         
         int previous_yaw = YawSample;
         VuzixAPI.IWRGet6DTracking(out YawSample, out PitchSample, out RollSample, out XSample, out YSample, out ZSample);
         
         int delta = YawSample - previous_yaw;
         int HALF_CIRCLE = 32768;
         if (Math.Abs(delta) > HALF_CIRCLE) {
            // We turned across the discontinuity at 180 degrees so modify the delta to 
            // reflect the probable angular motion
            if (delta > 0)
               delta -= (2 * HALF_CIRCLE);
            else
               delta += (2 * HALF_CIRCLE);
         }
         ContinuousYaw += delta;

         Sampled = true;
      }

      //-----------------------------------------------------------------------
      public double Yaw {
         get {
            if (!Sampled)
               SampleVuzixTracker();

            double yaw;
            if (ContinuousYawMode)
               yaw = ContinuousYaw * DataModeScale;
            else
               yaw = YawSample * DataModeScale;
               
            return yaw;
         }
      }

      //-----------------------------------------------------------------------
      public double Roll {
         get {
            if (!Sampled)
               SampleVuzixTracker();

            double roll = RollSample * DataModeScale;
            return roll;
         }
      }

      //-----------------------------------------------------------------------
      public double Pitch {
         get {
            if (!Sampled)
               SampleVuzixTracker();

            double pitch = PitchSample * DataModeScale;
            return pitch;
         }
      }

      //-----------------------------------------------------------------------
      public int X {
         get {
            if (!Sampled)
               SampleVuzixTracker();

            return XSample;
         }
      }

      //-----------------------------------------------------------------------
      public int Y {
         get {
            if (!Sampled)
               SampleVuzixTracker();

            return YSample;
         }
      }

      //-----------------------------------------------------------------------
      public int Z {
         get {
            if (!Sampled)
               SampleVuzixTracker();

            return ZSample;
         }
      }
   }

   //==========================================================================
   //                          VuzixTrackerPluginGlobal
   //==========================================================================
    [Global(Name = "vuzix")]
    [Documentation("Head tracking from Vuzix video eyewear, not supported in 64-bit FreePIE")]
    [Deprecated]
    public class VuzixTrackerPluginGlobal
    {
        private readonly VuzixTrackerPlugin vuzix;

        //-----------------------------------------------------------------------
        public VuzixTrackerPluginGlobal(VuzixTrackerPlugin plugin)
        {
            vuzix = plugin;
        }

        //-----------------------------------------------------------------------

        [Documentation("Sets the unit of yaw, pitch and roll, degrees by default")]
        public VuzixDataUnits DataUnits
        {
            set { vuzix.SetDataUnits(value); }
        }

        [Documentation("When true, yaw keeps increasing past a full turn instead of wrapping around")]
        public bool continuousYawMode
        {
            get { return vuzix.ContinuousYawMode; }
            set { vuzix.ContinuousYawMode = value; }
        }

        [Documentation("Head yaw in the unit set with DataUnits")]
        public double yaw
        {
            get { return vuzix.Yaw; }
        }

        [Documentation("Head pitch in the unit set with DataUnits")]
        public double pitch
        {
            get { return vuzix.Pitch; }
        }

        [Documentation("Head roll in the unit set with DataUnits")]
        public double roll
        {
            get { return vuzix.Roll; }
        }

        [Documentation("Head x position")]
        public double x
        {
            get { return vuzix.X; }
        }

        [Documentation("Head y position")]
        public double y
        {
            get { return vuzix.Y; }
        }

        [Documentation("Head z position")]
        public double z
        {
            get { return vuzix.Z; }
        }
    }
}
