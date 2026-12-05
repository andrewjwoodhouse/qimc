using ImageMagick;
using ImageMagick.Drawing;

namespace qimc
{
    public static class CaptionRenderer
    {
        public static readonly string[] PositionPresets =
        {
            "Center",
            "Top Left",
            "Top Center",
            "Top Right",
            "Bottom Left",
            "Bottom Center",
            "Bottom Right"
        };

        /// <summary>
        /// Renders a caption onto a tightly-sized transparent MagickImage at 96 DPI,
        /// preserving font family, size, bold/italic style, colour, and opacity (0-100%).
        /// </summary>
        public static MagickImage RenderCaption(string text, Font font, Color color, int opacityPercent)
        {
            var fontStyle = font.Italic ? FontStyleType.Italic : FontStyleType.Normal;
            var fontWeight = font.Bold ? FontWeight.Bold : FontWeight.Normal;
            var magickColor = Globals.ColorToMagickColor(color);

            var metricsDrawables = new Drawables()
                .Density(96)
                .Font(font.FontFamily.Name, fontStyle, fontWeight, FontStretch.Normal)
                .FontPointSize(font.Size);
            var metrics = metricsDrawables.FontTypeMetrics(text);

            const int pad = 6;
            uint canvasWidth = (uint)Math.Max(16, (metrics != null ? Math.Ceiling(metrics.TextWidth) : font.Size * text.Length) + pad * 2);
            double measuredHeight = metrics != null
                ? Math.Max(metrics.TextHeight, metrics.Ascent + Math.Abs(metrics.Descent))
                : font.Height;
            uint canvasHeight = (uint)Math.Max(16, Math.Ceiling(measuredHeight) + pad * 2);
            double baselineY = (metrics != null && metrics.Ascent > 0 ? metrics.Ascent : font.Height * 0.8) + pad;

            var captionImage = new MagickImage(MagickColors.Transparent, canvasWidth, canvasHeight);
            captionImage.Density = new Density(96);

            var drawables = new Drawables()
                .Density(96)
                .Font(font.FontFamily.Name, fontStyle, fontWeight, FontStretch.Normal)
                .FontPointSize(font.Size)
                .StrokeColor(MagickColors.None)
                .FillColor(magickColor)
                .TextAlignment(TextAlignment.Left)
                .Text(pad, baselineY, text);
            drawables.Draw(captionImage);

            double alphaValue = Math.Clamp(opacityPercent / 100.0, 0.0, 1.0);
            if (alphaValue < 1.0)
            {
                captionImage.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaValue);
            }

            return captionImage;
        }

        /// <summary>
        /// Calculates the top-left pixel position for placing a caption onto an image using a named preset.
        /// </summary>
        public static Point CalculatePresetPosition(int imageWidth, int imageHeight, int captionWidth, int captionHeight, string preset)
        {
            int margin = Math.Max(12, Math.Min(imageWidth, imageHeight) / 30);

            Point pos = preset switch
            {
                "Top Left" => new Point(margin, margin),
                "Top Center" => new Point((imageWidth - captionWidth) / 2, margin),
                "Top Right" => new Point(imageWidth - captionWidth - margin, margin),
                "Bottom Left" => new Point(margin, imageHeight - captionHeight - margin),
                "Bottom Center" => new Point((imageWidth - captionWidth) / 2, imageHeight - captionHeight - margin),
                "Bottom Right" => new Point(imageWidth - captionWidth - margin, imageHeight - captionHeight - margin),
                _ => new Point((imageWidth - captionWidth) / 2, (imageHeight - captionHeight) / 2)
            };

            int maxX = Math.Max(0, imageWidth - captionWidth);
            int maxY = Math.Max(0, imageHeight - captionHeight);
            return new Point(Math.Clamp(pos.X, 0, maxX), Math.Clamp(pos.Y, 0, maxY));
        }
    }
}

