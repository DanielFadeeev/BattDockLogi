using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace BattDockLogi
{
    // "BattDockLogi.exe --probe": lists the Logitech HID interfaces and what the app reads from them,
    // and with --raw the HID++ / Centurion traffic too. Meant to be pasted into a GitHub issue.
    static class Probe
    {
        public static int Run()
        {
            IntPtr output = GetStdHandle(-11);
            if ((output == IntPtr.Zero || output == new IntPtr(-1)) && !AttachConsole(-1)) AllocConsole();
            if (Console.IsOutputRedirected)
                Console.SetOut(new System.IO.StreamWriter(Console.OpenStandardOutput(), new System.Text.UTF8Encoding(false)) { AutoFlush = true });
            else Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine();
            bool diag = Environment.GetCommandLineArgs().Contains("--diag");
            Console.WriteLine(App.AppName + " " + App.VersionText + (diag ? " | diagnostics" : " | probe"));
            if (diag) Console.WriteLine("Windows {0} | {1}-bit | CLR {2}", Environment.OSVersion.Version, IntPtr.Size * 8, Environment.Version);
            Console.WriteLine();
            foreach (HidInfo h in Hid.Enumerate(0x046D).OrderBy(h => h.InterfaceKey))
                Console.WriteLine("  " + h);
            Console.WriteLine();

            bool raw = Environment.GetCommandLineArgs().Contains("--raw");
            Log.Echo = line =>
            {
                if (raw || (diag && !line.Contains(" <- ") && !line.Contains(" -> ") && !line.Contains(" <= ") && !line.Contains(" => "))) Console.WriteLine(line);
            };
            var m = new DeviceManager();   // no registry: nothing is remembered from a probe
            m.SetBluetooth(diag || Settings.Load().BluetoothLE);
            System.Collections.Generic.List<LogiDevice> latest = null;
            m.Changed += list => latest = list;
            m.Start();
            Thread.Sleep(8000);
            m.Dispose();
            if (latest == null || latest.Count == 0) Console.WriteLine("No battery reports received in 8 seconds.");
            else
            {
                Console.WriteLine("--- devices");
                foreach (LogiDevice d in latest)
                    Console.WriteLine("  {0,-8} {1,-28} {2,-9} {3,-10} {4}", d.Id.StartsWith("ble-") ? "BLE" : d.Id, d.Name, d.Kind, d.Connected ? d.Connection : "offline",
                        d.Battery == null ? "-" : L.Pct(d.Battery.Percent) + " " + d.Battery.State + (d.Battery.Millivolts > 0 ? " " + d.Battery.Millivolts + " mV" : ""));
            }
            Log.Echo = null;
            Console.WriteLine();
            return 0;
        }

        [DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int handle);
        [DllImport("kernel32.dll")] static extern bool AttachConsole(int pid);
        [DllImport("kernel32.dll")] static extern bool AllocConsole();
    }
}
