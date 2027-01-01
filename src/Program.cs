using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace BattDockLogi
{
    static class Program
    {
        // --dev: runs next to the installed copy for testing (own settings).
        public static bool Dev { get; private set; }

        [STAThread]
        static int Main(string[] args)
        {
            // --probe: print what is found to the console (for bug reports).
            if (args.Contains("--probe") || args.Contains("--diag")) return Probe.Run();

            Dev = args.Contains("--dev");
            if (Dev) Settings.Key = @"Software\TaskbarLogiBattery.Dev";

            string restart;
            bool owned;
            using (var mutex = new Mutex(true, Dev ? "TaskbarLogiBattery_Dev" : "TaskbarLogiBattery_SingleInstance", out owned))
            {
                if (!owned)
                {
                    // Already running: started again from the Start menu, so open the flyout of that copy.
                    if (!args.Contains(Autostart.Arg))
                    {
                        IntPtr other = FindWindow(null, App.WindowTitle);
                        if (other != IntPtr.Zero) PostMessage(other, App.ShowFlyoutMessage, IntPtr.Zero, IntPtr.Zero);
                    }
                    return 0;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                var app = new App();
                Application.Run(app);
                restart = app.RestartPath;
                mutex.ReleaseMutex();
            }
            if (restart != null)
            {
                try { System.Diagnostics.Process.Start(restart, Dev ? "--dev" : ""); }
                catch (System.ComponentModel.Win32Exception)
                {
                    MessageBox.Show(L.T("Start the new version manually.", "Yeni sürümü elle başlatın.",
                        "Запустите новую версию вручную.") + Environment.NewLine + restart, App.AppName);
                }
            }
            return 0;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string name);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr w, IntPtr l);
    }
}
