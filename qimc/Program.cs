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
            ApplicationConfiguration.Initialize();


            // Check if this is the first run
            if (Properties.Settings.Default.FirstRun == true)
            {
                // Show the settings form
                using (var settingsForm = new fSettings())
                {
                    settingsForm.ShowDialog();
                }

                // Set FirstRun to true and save
                Properties.Settings.Default.FirstRun = false;
                Properties.Settings.Default.Save();
            }

            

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



