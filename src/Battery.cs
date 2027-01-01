using System;

namespace BattDockLogi
{
    enum ChargeState { Discharging, Charging, Full, Error }

    enum DeviceKind { Other, Keyboard, Mouse, Headset, Gamepad, Trackball, Numpad, Presenter, Webcam, Speaker, Wheel }

    class BatteryReading
    {
        public int Percent;          // 0-100
        public bool Approximate;     // only a coarse level is known (full / good / low / critical)
        public ChargeState State;
        public int Millivolts;       // voltage-type features only

        public bool OnCharger { get { return State == ChargeState.Charging || State == ChargeState.Full; } }

        public BatteryReading Clone() { return (BatteryReading)MemberwiseClone(); }

        public bool SameAs(BatteryReading other)
        {
            return other != null && other.Percent == Percent && other.State == State && other.Approximate == Approximate;
        }

        // HID++ 1.0 short register replies contain three payload bytes.
        public static BatteryReading Legacy(byte register, byte[] report)
        {
            if (report == null || report.Length < 7 || report[2] != 0x81 || report[3] != register) return null;
            int level = report[4];
            if (register == 0x0D && level <= 100)
            {
                int status = report[6] & 0xF0;
                if (status != 0x30 && status != 0x50 && status != 0x90) return null;
                return new BatteryReading { Percent = level, State = status == 0x50 ? ChargeState.Charging :
                    status == 0x90 ? ChargeState.Full : ChargeState.Discharging };
            }
            if (register != 0x07 || (level != 1 && level != 3 && level != 5 && level != 7)) return null;
            int flags = report[5];
            return new BatteryReading {
                Approximate = true, Percent = level == 7 ? 100 : level == 5 ? 60 : level == 3 ? 20 : 5,
                State = (flags & 0x21) == 0x21 ? ChargeState.Charging :
                    (flags & 0x22) == 0x22 ? ChargeState.Full : ChargeState.Discharging
            };
        }

        // Li-ion discharge curve (mV -> %) for devices that only report a voltage (HID++ 0x1001 / 0x1F20).
        static readonly int[,] Curve =
        {
            { 4186, 100 }, { 4156, 99 }, { 4113, 95 }, { 4067, 90 }, { 3989, 80 }, { 3922, 70 }, { 3890, 65 }, { 3859, 60 }, { 3833, 55 }, { 3811, 50 },
            { 3778, 40 }, { 3751, 30 }, { 3717, 20 }, { 3697, 15 }, { 3671, 10 }, { 3646, 5 },
            { 3633, 4 }, { 3612, 3 }, { 3579, 2 }, { 3537, 1 }, { 3500, 0 }
        };

        public static int PercentFromVoltage(int mv)
        {
            if (mv >= Curve[0, 0]) return 100;
            for (int i = 1; i < Curve.GetLength(0); i++)
            {
                if (mv < Curve[i, 0]) continue;
                double t = (double)(mv - Curve[i, 0]) / (Curve[i - 1, 0] - Curve[i, 0]);
                return (int)Math.Round(Curve[i, 1] + t * (Curve[i - 1, 1] - Curve[i, 1]));
            }
            return 0;
        }
    }

    // Require a second sample in the same direction for small voltage fluctuations.
    // Direct device percentages, charging transitions and critical readings bypass the filter.
    sealed class VoltageFilter
    {
        int pendingDirection;
        public void Apply(BatteryReading next, BatteryReading previous)
        {
            int delta = previous == null ? 0 : next.Percent - previous.Percent;
            if (previous != null && previous.Millivolts > 0 && next.Millivolts > 0 &&
                next.State == previous.State && next.Percent > 5 && next.Percent < 100 &&
                delta != 0 && Math.Abs(delta) <= 2 && Math.Sign(delta) != pendingDirection)
            {
                pendingDirection = Math.Sign(delta);
                next.Percent = previous.Percent;
            }
            else pendingDirection = 0;
        }
    }

    // A device as the UI sees it (a snapshot; the DeviceManager owns the live copy).
    class LogiDevice
    {
        public string Id;              // stable: "w<wireless pid>", "c<usb pid>", "p<usb pid>"
        public string Name;
        public DeviceKind Kind;
        public int LowThreshold;
        public bool Connected;
        public string Connection;      // "LIGHTSPEED", "USB", ...
        public BatteryReading Battery; // last known (kept while disconnected)
        public DateTime LastSeen;      // UTC

        public LogiDevice Clone()
        {
            var d = (LogiDevice)MemberwiseClone();
            if (Battery != null) d.Battery = Battery.Clone();
            return d;
        }
    }
}
