using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public static class Globals
    {
        public static uint JPEGQuality = 90;
        public static MagickImage myImage;
        public static int waterMarkTransparency = 0; // 0 = fully opaque, 100 = fully transparent
        public static uint waterMarkWidth = 200;
        public static uint waterMarkHeight = 200;
        public static Font waterMarkFont = new Font("Arial", 8.25F);
        public static MagickColor captionColor = MagickColor.FromRgb(255, 0, 0);
        public static uint myQuantizeColors = 16;
        public static string myTempPath = Path.GetTempPath();
        public static Color srcColor = Color.White;
        public static Color tgtColor = Color.White;
        public static string originalFilename;
        public static uint mySkewPct = 40;
        public static float myMaxMemPct = 0.25F;
        public static string folderConvExt = "Jpeg";
        public static string folderConvExtTarget = "PNG";
        public static string folderPath = "";
        public static string ocrDataPath = "";
        public static string ocrLang = "eng";
        public static bool OCREnabled = false;
        public static int batchWorkerThreads = 0; // 0 = Auto

        /// <summary>
        /// Returns the effective number of parallel workers to use for Convert Folder batch jobs.
        /// </summary>
        public static int GetEffectiveBatchWorkerCount()
        {
            int cores = Math.Max(1, Environment.ProcessorCount);
            if (batchWorkerThreads > 0)
            {
                return Math.Clamp(batchWorkerThreads, 1, cores);
            }
            return Math.Clamp(cores / 2, 1, 4);
        }

        /// <summary>
        /// Safely replaces Globals.myImage, disposing the previous instance if different.
        /// </summary>
        public static void SetImage(MagickImage newImage)
        {
            if (ReferenceEquals(myImage, newImage))
                return;

            myImage?.Dispose();
            myImage = newImage;
        }

        /// <summary>
        /// Converts a System.Drawing.Color (8-bit channels) to a Q16 MagickColor.
        /// </summary>
        public static MagickColor ColorToMagickColor(Color color)
        {
            return MagickColor.FromRgba(color.R, color.G, color.B, color.A);
        }

        /// <summary>
        /// Converts a Q16 MagickColor (16-bit channels) to a System.Drawing.Color (8-bit channels).
        /// </summary>
        public static Color MagickColorToColor(MagickColor magickColor)
        {
            if (magickColor == null)
                return Color.White;

            return Color.FromArgb(
                (byte)(magickColor.A >> 8),
                (byte)(magickColor.R >> 8),
                (byte)(magickColor.G >> 8),
                (byte)(magickColor.B >> 8)
            );
        }

        /// <summary>
        /// Loads all application globals from persisted user settings and initializes Magick.NET temp path.
        /// </summary>
        public static void LoadFromSettings()
        {
            var settings = Properties.Settings.Default;

            string tempPath = settings.TempDirectory;
            if (string.IsNullOrWhiteSpace(tempPath) || !Directory.Exists(tempPath))
            {
                tempPath = Path.GetTempPath();
                settings.TempDirectory = tempPath;
            }

            myTempPath = tempPath;
            try
            {
                MagickNET.SetTempDirectory(myTempPath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to set Magick.NET temp directory '{myTempPath}': {ex.Message}");
            }

            myMaxMemPct = (settings.MaxMemPct > 0f && settings.MaxMemPct <= 1f)
                ? settings.MaxMemPct
                : 0.25f;

            JPEGQuality = settings.JpegQuality;
            myQuantizeColors = Math.Max(2u, settings.QuantizeColours);
            mySkewPct = settings.SkewPct;
            waterMarkTransparency = Math.Clamp(settings.WatermarkTransparency, 0, 100);
            waterMarkWidth = Math.Max(1u, settings.WatermarkWidth);
            waterMarkHeight = Math.Max(1u, settings.WatermarkHeight);
            waterMarkFont = settings.WatermarkFont ?? new Font("Arial", 8.25F);
            captionColor = ColorToMagickColor(settings.CaptionColor);
            ocrDataPath = settings.OCRDataPath ?? string.Empty;
            OCREnabled = settings.OCREnabled;
            batchWorkerThreads = Math.Clamp(settings.BatchWorkerThreads, 0, Math.Max(1, Environment.ProcessorCount));
        }

        /// <summary>
        /// Returns total installed physical memory in bytes.
        /// </summary>
        public static ulong GetTotalPhysicalMemory()
        {
            return new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory;
        }

        /// <summary>
        /// Applies the Magick.NET memory limit as a fraction of total physical RAM (0 &lt; maxMemPct &lt;= 1).
        /// </summary>
        public static void ApplyMemoryLimit(float maxMemPct)
        {
            if (maxMemPct <= 0f || maxMemPct > 1f)
            {
                maxMemPct = 0.25f;
            }

            ulong totalMem = GetTotalPhysicalMemory();
            ulong memToAllocate = (ulong)(totalMem * (double)maxMemPct);
            ResourceLimits.Memory = memToAllocate;

            double gib = memToAllocate / (1024.0 * 1024.0 * 1024.0);
            Debug.WriteLine($"Magick.NET memory limit set to {gib:F2} GiB ({maxMemPct:P0})");
        }
    }
}
