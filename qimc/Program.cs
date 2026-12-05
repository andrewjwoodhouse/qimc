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
            ApplicationConfiguration.Initialize();

            // Ensure Tesseract locates its native x64 DLLs cleanly when published as a single-file self-extracting .exe
            Tesseract.TesseractEnviornment.CustomSearchPath = AppContext.BaseDirectory;

            // Initialize globals and safe defaults before showing any form
            Globals.LoadFromSettings();

            // Check if this is the first run
            if (Properties.Settings.Default.FirstRun)
            {
                using (var settingsForm = new fSettings())
                {
                    settingsForm.ShowDialog();
                }

                Properties.Settings.Default.FirstRun = false;
                Properties.Settings.Default.Save();
                Globals.LoadFromSettings();
            }

            // Apply configured memory allocation limit
            try
            {
                Globals.ApplyMemoryLimit(Globals.myMaxMemPct);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to apply memory limit: {ex}");
                MessageBox.Show($"Unable to configure memory limit: {ex.Message}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Application.Run(new fMain());
        }
    }
}
