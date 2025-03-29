using ImageMagick;

namespace qimc
{
    public static class Globals
    {
        public static uint JPEGQuality = Properties.Settings.Default.JpegQuality;
        public static MagickImage myImage = null; // the image we'll be working with
        public static ExifProfile myExifData = null; // for later use
        public static string outFile = null;
        public static uint myQuantizeColors = Properties.Settings.Default.QuantizeColours;
        public static string myTempPath = Properties.Settings.Default.TempDirectory;
        public static Color srcColor = Color.White; // defaults for colour change dialog
        public static Color tgtColor = Color.White; // defaults for colour change dialog
        public static string originalFilename = null;
        public static uint mySkewPct = 40;
        public static float myMaxMemPct = 0.25F;
        public static string folderConvExt = "jpg"; // source extension for folder conversion
        public static string folderConvExtTarget = "jpg"; // target format for folder conversion
        public static string folderPath = "";
        

    }
}
