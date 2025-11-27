using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public static class Globals
    {
        public static uint JPEGQuality = Properties.Settings.Default.JpegQuality;
        public static MagickImage myImage = new MagickImage(); // now supports multiple images
        public static MagickImage waterMarkImg = null; // the image we'll be using for adding a watermark
        public static int waterMarkLocation = 0; // location of watermark
        public static int waterMarkTransparency = 50; // transparency of watermark (100 - fully opaque, 0 - fully transparent
        public static uint waterMarkWidth = 100; // width of watermark
        public static uint waterMarkHeight = 100; // height of watermark
        // public static Font waterMarkFont = new Font("Arial", 12, FontStyle.Bold); // font for text watermark
        public static Font waterMarkFont = Properties.Settings.Default.WatermarkFont;

        public static MagickColor captionColor = MagickColor.FromRgba(255,255,255,255); // color for caption text
        public static ExifProfile myExifData = null; // for later use
        public static string outFile = null;
        public static uint myQuantizeColors = Properties.Settings.Default.QuantizeColours;
        public static string myTempPath = Properties.Settings.Default.TempDirectory;
        public static Color srcColor = Color.White; // defaults for colour change dialog
        public static Color tgtColor = Color.White; // defaults for colour change dialog
        public static string originalFilename = null;
        public static uint mySkewPct = 40;
        public static float myMaxMemPct = 0.25F;
        public static string folderConvExt = "Jpeg"; // source extension for folder conversion
        public static string folderConvExtTarget = "Jpeg"; // target format for folder conversion
        public static string folderPath = "";
        public static string ocrDataPath = "";
        public static string ocrLang = "eng";   // future use
        public static bool OCREnabled = false; 



    }
}
