using System;
using BattDockLogi;

static class BatteryTests
{
    static void Check(bool ok)
    {
        if (!ok) throw new Exception("Battery regression");
    }

    static BatteryReading Voltage(int percent)
    {
        return new BatteryReading { Percent = percent, Millivolts = 3811 };
    }

    public static void Run()
    {
        for (int n = 0; n < 7; n++) Check(BatteryReading.Legacy(7, new byte[n]) == null);
        var charge = BatteryReading.Legacy(13, new byte[] { 16, 1, 129, 13, 64, 0, 0x50 });
        Check(charge.Percent == 64 && charge.State == ChargeState.Charging);
        Check(BatteryReading.Legacy(13, new byte[] { 16, 1, 129, 13, 255, 0, 0x30 }) == null);
        var coarse = BatteryReading.Legacy(7, new byte[] { 16, 1, 129, 7, 3, 0, 0 });
        Check(coarse.Percent == 20 && coarse.Approximate);
        Check(BatteryReading.PercentFromVoltage(3811) == 50);
        for (int mv = 3100; mv < 4400; mv++)
            Check(BatteryReading.PercentFromVoltage(mv) <= BatteryReading.PercentFromVoltage(mv + 1));
        var device = new LogiDevice { Id = "test", Name = "Test", Kind = DeviceKind.Mouse,
            LowThreshold = 15, Connected = true, Connection = "USB", Battery = charge, LastSeen = DateTime.UtcNow };
        var snapshot = device.Clone();
        snapshot.Battery.Percent = 10;
        Check(device.Battery.Percent == 64 && snapshot.LowThreshold == 15);
        var filter = new VoltageFilter();
        var current = Voltage(50);
        foreach (int p in new[] { 49, 51, 48 })
        {
            var noisy = Voltage(p);
            filter.Apply(noisy, current);
            Check(noisy.Percent == 50);
        }
        var steady = Voltage(49);
        filter.Apply(steady, current);
        Check(steady.Percent == 49);
        var critical = Voltage(5);
        filter.Apply(critical, Voltage(6));
        Check(critical.Percent == 5);
        Console.WriteLine("Legacy reports and voltage tests passed");
    }
}
