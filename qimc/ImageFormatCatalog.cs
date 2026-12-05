using ImageMagick;
using System.Drawing.Imaging;

namespace qimc
{
    /// <summary>
    /// Centralized image format definitions, SVG/RAW loading helpers, multi-resolution ICO export,
    /// clipboard conversion, and folder navigation helpers.
    /// </summary>
    public static class ImageFormatCatalog
    {
        public static readonly string[] AllSupportedOpenExtensions =
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff",
            ".webp", ".heic", ".heif", ".tga", ".avif", ".jxl",
            ".ico", ".svg", ".psd", ".pcx",
            ".dng", ".cr2", ".cr3", ".nef", ".arw", ".orf", ".rw2"
        };

        public static string OpenFileDialogFilter =>
            "All Supported Images|" + string.Join(";", AllSupportedOpenExtensions.Select(e => "*" + e)) +
            "|Standard Photos (*.jpg;*.jpeg;*.png;*.webp;*.heic;*.avif;*.jxl)|*.jpg;*.jpeg;*.png;*.webp;*.heic;*.heif;*.avif;*.jxl" +
            "|Camera RAW (*.dng;*.cr2;*.cr3;*.nef;*.arw;*.orf;*.rw2)|*.dng;*.cr2;*.cr3;*.nef;*.arw;*.orf;*.rw2" +
            "|Vector & Icons (*.svg;*.ico)|*.svg;*.ico" +
            "|TIFF / BMP / GIF / TGA / PSD / PCX|*.tif;*.tiff;*.bmp;*.gif;*.tga;*.psd;*.pcx" +
            "|All Files (*.*)|*.*";

        public static bool IsSupportedImageFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            string ext = Path.GetExtension(filePath);
            return AllSupportedOpenExtensions.Any(e => e.Equals(ext, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Loads an image file with format-appropriate read settings (e.g., high-DPI transparent SVG rasterization
        /// or fast libjpeg DCT shrink-on-load when downscaling JPEGs).
        /// </summary>
        public static MagickImage LoadImage(string filePath, uint? targetMaxWidth = null, uint? targetMaxHeight = null)
        {
            string ext = Path.GetExtension(filePath);
            if (ext.Equals(".svg", StringComparison.OrdinalIgnoreCase))
            {
                var readSettings = new MagickReadSettings
                {
                    BackgroundColor = MagickColors.Transparent,
                    Density = new Density(300, 300)
                };
                return new MagickImage(filePath, readSettings);
            }

            if (targetMaxWidth.HasValue && targetMaxHeight.HasValue &&
                (ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)))
            {
                // Hint libjpeg to decode at a smaller DCT scale (2x-8x faster & much lower RAM when downscaling)
                var readSettings = new MagickReadSettings();
                readSettings.SetDefine(MagickFormat.Jpeg, "size", $"{targetMaxWidth.Value * 2}x{targetMaxHeight.Value * 2}");
                return new MagickImage(filePath, readSettings);
            }

            return new MagickImage(filePath);
        }

        /// <summary>
        /// Writes an image as a standard multi-resolution Windows Icon (.ico) containing 16, 32, 48, and 256 px frames.
        /// </summary>
        public static void WriteMultiSizeIcon(MagickImage source, string outputPath)
        {
            uint[] sizes = { 16, 32, 48, 256 };
            using var collection = new MagickImageCollection();
            foreach (uint size in sizes)
            {
                var frame = (MagickImage)source.Clone();
                frame.BackgroundColor = MagickColors.Transparent;
                if (!frame.HasAlpha)
                    frame.Alpha(AlphaOption.Set);
                frame.Resize(size, size);
                frame.Extent(size, size, Gravity.Center, MagickColors.Transparent);
                frame.Format = MagickFormat.Png;
                collection.Add(frame);
            }
            collection.Write(outputPath, MagickFormat.Ico);
        }

        /// <summary>
        /// Writes a MagickImage to a file, handling multi-size ICO and JPEG quality cleanly.
        /// </summary>
        public static void WriteImage(MagickImage image, string filePath, MagickFormat format, uint jpegQuality)
        {
            if (format == MagickFormat.Ico)
            {
                WriteMultiSizeIcon(image, filePath);
                return;
            }

            image.Format = format;
            if (format == MagickFormat.Jpeg || format == MagickFormat.Jpg ||
                format == MagickFormat.WebP || format == MagickFormat.Avif || format == MagickFormat.Jxl)
            {
                image.Quality = jpegQuality;
            }
            image.Write(filePath);
        }

        /// <summary>
        /// Attempts to read an image from the Windows clipboard into a new MagickImage.
        /// </summary>
        public static bool TryGetMagickImageFromClipboard(out MagickImage image)
        {
            image = null;
            if (!Clipboard.ContainsImage())
                return false;

            using var clipImg = Clipboard.GetImage();
            if (clipImg == null)
                return false;

            using var ms = new MemoryStream();
            clipImg.Save(ms, ImageFormat.Png);
            ms.Position = 0;
            image = new MagickImage(ms);
            return true;
        }

        /// <summary>
        /// Copies the given MagickImage to the Windows clipboard.
        /// </summary>
        public static void CopyMagickImageToClipboard(MagickImage image)
        {
            if (image == null)
                return;

            using var bmp = image.ToBitmap();
            Clipboard.SetImage(bmp);
        }

        /// <summary>
        /// Returns sorted supported image file paths in the same directory as <paramref name="currentFilePath"/>.
        /// </summary>
        public static List<string> GetSiblingImages(string currentFilePath)
        {
            if (string.IsNullOrWhiteSpace(currentFilePath))
                return new List<string>();

            string dir = Path.GetDirectoryName(currentFilePath);
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
                return new List<string>();

            try
            {
                return Directory.EnumerateFiles(dir)
                    .Where(IsSupportedImageFile)
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }
    }
}

