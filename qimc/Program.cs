using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // we need to support HighDPI devices
            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // handle memory allocation
            float myMaxMemPct = Properties.Settings.Default.MaxMemPct;
            long totalMem = (long)new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory;

            try
            {
                float memToAllocate = (float)totalMem * ((float)myMaxMemPct);
                ResourceLimits.Memory = (ulong)(memToAllocate);
                Debug.WriteLine("Memory to allocate: {0}", memToAllocate.ToString(), "");
            }
            catch (Exception ex)
            {
                String errMsg = "Oh no. Something went wrong. Please try again." + ex.Message;
                MessageBox.Show(errMsg);
            }
            Application.Run(new fMain());

        }

        //  dllimport of SetProcessDPIAware() function 
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}



