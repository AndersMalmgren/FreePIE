using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FreePIE.Core.Contracts;
using FreePIE.Core.Plugins.Ffb;
using FreePIE.Core.Plugins.Globals;
using FreePIE.Core.Plugins.Strategies;
using Vortice.DirectInput;

namespace FreePIE.Core.Plugins
{
    [GlobalType(Type = typeof(JoystickGlobal), IsIndexed = true)]
    public class JoystickPlugin : Plugin
    {
        private List<Device> devices;

        public override object CreateGlobal()
        {
            var directInput = DInput.DirectInput8Create();
            var handle = Process.GetCurrentProcess().MainWindowHandle;
            devices = new List<Device>();

            var diDevices = directInput.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly);
            var creator = new Func<DeviceInstance, JoystickGlobal>(d =>
            {
                var controller = directInput.CreateDevice(d.InstanceGuid);
                controller.SetDataFormat<RawJoystickState>();
                controller.SetCooperativeLevel(handle, CooperativeLevel.Exclusive | CooperativeLevel.Background);
                controller.Acquire();

                var device = new Device(controller);
                devices.Add(device);
                return new JoystickGlobal(device);
            });
            
            return new GlobalIndexer<JoystickGlobal, int, string>(intIndex => creator(diDevices[intIndex]),(strIndex, idx) =>
            {
                    var d = diDevices.Where(di => di.InstanceName == strIndex).ToArray();
                    return d.Length > 0 && d.Length > idx ? creator(d[idx]) : null;
            });
        }

        public override void Stop()
        {
            devices.ForEach(d => d.Dispose());
        }

        public override void DoBeforeNextExecute()
        {
            devices.ForEach(d => d.Reset());
            devices.ForEach(d => d.FlushFfb());
        }

        public override string FriendlyName
        {
            get { return "Joystick"; }
        }
    }

    public class Device : IDisposable
    {
        private const int AxisRange = 32767;

        private readonly IDirectInputDevice8 joystick;
        private JoystickState state;
        private readonly GetPressedStrategy<int> getPressedStrategy;
        private DirectInputFfbDevice ffbDevice;
        private FfbSinkGlobal ffb;

        public Device(IDirectInputDevice8 joystick)
        {
            this.joystick = joystick;
            foreach (var deviceObject in joystick.GetObjects(DeviceObjectTypeFlags.Axis))
                joystick.GetObjectPropertiesById(deviceObject.ObjectId).Range = new InputRange(-AxisRange, AxisRange);

            getPressedStrategy = new GetPressedStrategy<int>(GetDown);
        }

        public void Dispose()
        {
            if (ffbDevice != null)
                ffbDevice.Dispose();

            joystick.Dispose();
        }

        public JoystickState State
        {
            get { return state ?? (state = joystick.GetCurrentJoystickState()); }
        }

        public FfbSinkGlobal Ffb
        {
            get
            {
                if (ffb != null)
                    return ffb;

                ffbDevice = new DirectInputFfbDevice(joystick);
                return ffb = new FfbSinkGlobal(ffbDevice);
            }
        }

        public void Reset()
        {
            state = null;
        }

        public void FlushFfb()
        {
            if (ffb != null)
                ffb.Flush();
        }

        public static double Normalize(int value)
        {
            return AxisScale.ToNormalized(value, -AxisRange, AxisRange);
        }

        public bool GetPressed(int button)
        {
            return getPressedStrategy.IsPressed(button);
        }

        public bool GetDown(int button)
        {
            return State.Buttons[button];
        }
    }

    [Global(Name = "joystick")]
    [Documentation("Reads joysticks and gamepads through DirectInput, index by device number or name, joystick[0] or joystick['name']")]
    public class JoystickGlobal
    {
        private readonly Device device;

        public JoystickGlobal(Device device)
        {
            this.device = device;
        }

        private JoystickState State { get { return device.State; } }

        [Documentation("Force feedback of the device")]
        public FfbSinkGlobal ffb { get { return device.Ffb; } }

        [Documentation("True once when the button goes down, false until it has been released and pressed again")]
        public bool getPressed(int button)
        {
            return device.GetPressed(button);
        }

        [Documentation("True while the button is down")]
        public bool getDown(int button)
        {
            return device.GetDown(button);
        }

        [Documentation("X axis, -1 to 1")]
        public double x
        {
            get { return Device.Normalize(State.X); }
        }

        [Documentation("Y axis, -1 to 1")]
        public double y
        {
            get { return Device.Normalize(State.Y); }
        }

        [Documentation("Z axis, -1 to 1")]
        public double z
        {
            get { return Device.Normalize(State.Z); }
        }

        [Documentation("X rotation axis, -1 to 1")]
        public double xRotation
        {
            get { return Device.Normalize(State.RotationX); }
        }

        [Documentation("Y rotation axis, -1 to 1")]
        public double yRotation
        {
            get { return Device.Normalize(State.RotationY); }
        }

        [Documentation("Z rotation axis, -1 to 1")]
        public double zRotation
        {
            get { return Device.Normalize(State.RotationZ); }
        }

        [Documentation("The slider axes, -1 to 1")]
        public double[] sliders
        {
            get { return State.Sliders.Select(Device.Normalize).ToArray(); }
        }

        [Documentation("The point of view hats, the angle in hundredths of a degree clockwise from north or -1 when centered")]
        public int[] pov
        {
            get { return State.PointOfViewControllers; }
        }
    }
}
