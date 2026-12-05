using ImageMagick;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace qimc
{
    /// <summary>
    /// High-performance helpers for large-image display proxies, memory-budgeted Undo/Redo
    /// with transparent lossless Q16 temp-file spilling, and tiled copy-on-write brush undo.
    /// </summary>
    internal static class ImagePerformanceHelpers
    {
        public const int DefaultDisplayProxyMaxDimension = 2560;

        /// <summary>
        /// Creates a screen-resolution GDI+ Bitmap proxy from a MagickImage.
        /// Keeps large 24-60MP images fast to display and repaint without altering the full-res Q16 source.
        /// </summary>
        public static Bitmap CreateDisplayBitmap(MagickImage source, int maxDimension = DefaultDisplayProxyMaxDimension)
        {
            if (source == null)
                return null;

            uint maxDim = (uint)Math.Max(64, maxDimension);
            if (source.Width <= maxDim && source.Height <= maxDim)
            {
                return source.ToBitmap();
            }

            using var proxy = (MagickImage)source.Clone();
            proxy.Thumbnail(maxDim, maxDim);
            return proxy.ToBitmap();
        }

        /// <summary>
        /// Estimates uncompressed Q16 RGBA pixel cache memory in bytes for a MagickImage.
        /// </summary>
        public static long EstimatePixelMemoryBytes(MagickImage image)
        {
            if (image == null)
                return 0;

            // Q16 = 2 bytes/channel × 4 channels (RGBA) = 8 bytes/pixel
            return (long)image.Width * image.Height * 8L;
        }

        /// <summary>
        /// Reads a single pixel's 8-bit Color directly from a Q16 MagickImage without allocating a full Bitmap.
        /// </summary>
        public static Color SamplePixelColor(MagickImage image, int x, int y)
        {
            if (image == null || image.Width == 0 || image.Height == 0)
                return Color.Black;

            int cx = Math.Clamp(x, 0, (int)image.Width - 1);
            int cy = Math.Clamp(y, 0, (int)image.Height - 1);

            using var pixels = image.GetPixelsUnsafe();
            var c = pixels.GetPixel(cx, cy)?.ToColor();
            return c != null
                ? Color.FromArgb((byte)(c.A >> 8), (byte)(c.R >> 8), (byte)(c.G >> 8), (byte)(c.B >> 8))
                : Color.Black;
        }
    }

    /// <summary>
    /// Represents a single Undo/Redo snapshot that lives in RAM while within the memory budget
    /// and transparently spills older large snapshots to lossless Q16 MIFF temp files so
    /// ImageMagick's active pixel cache never thrashes to disk.
    /// </summary>
    internal sealed class UndoSnapshot : IDisposable
    {
        private MagickImage _inMemoryImage;
        private string _tempFilePath;
        private bool _disposed;

        public long EstimatedMemoryBytes { get; }
        public bool IsInMemory => _inMemoryImage != null;

        public UndoSnapshot(MagickImage clonedImage)
        {
            _inMemoryImage = clonedImage ?? throw new ArgumentNullException(nameof(clonedImage));
            EstimatedMemoryBytes = ImagePerformanceHelpers.EstimatePixelMemoryBytes(clonedImage);
        }

        public bool TrySpillToDisk()
        {
            if (_disposed || _inMemoryImage == null)
                return false;

            string tempDir = !string.IsNullOrWhiteSpace(Globals.myTempPath) && Directory.Exists(Globals.myTempPath)
                ? Globals.myTempPath
                : Path.GetTempPath();
            string path = Path.Combine(tempDir, $"qimc_undo_{Guid.NewGuid():N}.miff");

            try
            {
                _inMemoryImage.Write(path, MagickFormat.Miff);
                _inMemoryImage.Dispose();
                _inMemoryImage = null;
                _tempFilePath = path;
                return true;
            }
            catch
            {
                TryDeleteFile(path);
                return false;
            }
        }

        public MagickImage RestoreAndDispose()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(UndoSnapshot));

            MagickImage restored;
            if (_inMemoryImage != null)
            {
                restored = _inMemoryImage;
                _inMemoryImage = null;
            }
            else if (!string.IsNullOrEmpty(_tempFilePath) && File.Exists(_tempFilePath))
            {
                restored = new MagickImage(_tempFilePath);
                TryDeleteFile(_tempFilePath);
                _tempFilePath = null;
            }
            else
            {
                throw new InvalidOperationException("Undo snapshot data is no longer available.");
            }

            _disposed = true;
            return restored;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _inMemoryImage?.Dispose();
            _inMemoryImage = null;

            if (!string.IsNullOrEmpty(_tempFilePath))
            {
                TryDeleteFile(_tempFilePath);
                _tempFilePath = null;
            }
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // Ignore temp cleanup errors
            }
        }
    }

    /// <summary>
    /// Copy-on-write 256×256 tiled snapshot for interactive brush strokes (Paintbrush, Blur, Pixelate).
    /// Only clones tiles actually touched by a stroke, reducing per-stroke undo memory by 50-100× on large photos.
    /// </summary>
    internal sealed class TiledStrokeSnapshot : IDisposable
    {
        public const int TileSize = 256;

        private readonly Dictionary<(int tx, int ty), Bitmap> _tiles = new();

        public bool HasCapturedTiles => _tiles.Count > 0;

        public void CaptureRegion(Bitmap source, Rectangle region)
        {
            if (source == null || region.Width <= 0 || region.Height <= 0)
                return;

            var clamped = Rectangle.Intersect(region, new Rectangle(0, 0, source.Width, source.Height));
            if (clamped.Width <= 0 || clamped.Height <= 0)
                return;

            int txStart = clamped.Left / TileSize;
            int txEnd = (clamped.Right - 1) / TileSize;
            int tyStart = clamped.Top / TileSize;
            int tyEnd = (clamped.Bottom - 1) / TileSize;

            for (int ty = tyStart; ty <= tyEnd; ty++)
            {
                for (int tx = txStart; tx <= txEnd; tx++)
                {
                    var key = (tx, ty);
                    if (_tiles.ContainsKey(key))
                        continue;

                    int x = tx * TileSize;
                    int y = ty * TileSize;
                    int w = Math.Min(TileSize, source.Width - x);
                    int h = Math.Min(TileSize, source.Height - y);
                    if (w <= 0 || h <= 0)
                        continue;

                    var tileRect = new Rectangle(x, y, w, h);
                    _tiles[key] = source.Clone(tileRect, PixelFormat.Format32bppArgb);
                }
            }
        }

        public void RestoreTo(Bitmap target)
        {
            if (target == null || _tiles.Count == 0)
                return;

            using var g = Graphics.FromImage(target);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.None;

            foreach (var ((tx, ty), tileBmp) in _tiles)
            {
                g.DrawImageUnscaled(tileBmp, tx * TileSize, ty * TileSize);
            }
        }

        public void Dispose()
        {
            foreach (var bmp in _tiles.Values)
            {
                bmp.Dispose();
            }
            _tiles.Clear();
        }
    }
}
