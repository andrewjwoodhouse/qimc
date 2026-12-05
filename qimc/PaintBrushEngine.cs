using System.Drawing.Drawing2D;

namespace qimc
{
    public enum BrushType
    {
        Paintbrush,
        Airbrush,
        Watercolor
    }

    /// <summary>
    /// Renders Paintbrush, Airbrush, and Watercolor brush strokes onto a transparent 32bpp RGBA paint layer.
    /// </summary>
    public static class PaintBrushEngine
    {
        private static readonly Random Rng = new();

        public static void DrawStrokeSegment(Graphics g, Point from, Point to, BrushType brushType, Color color, int thickness)
        {
            thickness = Math.Clamp(thickness, 1, 300);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;

            switch (brushType)
            {
                case BrushType.Paintbrush:
                    DrawPaintbrush(g, from, to, color, thickness);
                    break;

                case BrushType.Airbrush:
                    DrawAirbrush(g, from, to, color, thickness);
                    break;

                case BrushType.Watercolor:
                    DrawWatercolor(g, from, to, color, thickness);
                    break;
            }
        }

        private static void DrawPaintbrush(Graphics g, Point from, Point to, Color color, int thickness)
        {
            if (from == to)
            {
                float r = thickness / 2f;
                using var brush = new SolidBrush(color);
                g.FillEllipse(brush, from.X - r, from.Y - r, thickness, thickness);
                return;
            }

            using var pen = new Pen(color, thickness)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            g.DrawLine(pen, from, to);
        }

        private static void DrawAirbrush(Graphics g, Point from, Point to, Color color, int thickness)
        {
            float radius = Math.Max(1.5f, thickness / 2f);
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            float step = Math.Max(1.5f, thickness * 0.16f);
            int steps = Math.Max(1, (int)MathF.Ceiling(dist / step));

            int speckleCount = Math.Clamp((int)(radius * 0.7f), 3, 24);
            float dotSize = Math.Clamp(thickness * 0.055f, 1f, 3.2f);

            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : (float)i / steps;
                float cx = from.X + dx * t;
                float cy = from.Y + dy * t;

                // Soft feathered radial mist dab
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(cx - radius, cy - radius, radius * 2f, radius * 2f);
                    using var pgb = new PathGradientBrush(path)
                    {
                        CenterPoint = new PointF(cx, cy),
                        CenterColor = Color.FromArgb(24, color.R, color.G, color.B),
                        SurroundColors = new[] { Color.FromArgb(0, color.R, color.G, color.B) }
                    };
                    g.FillPath(pgb, path);
                }

                // Fine radial spray speckles (denser toward center, sparser at edge)
                using var speckBrush = new SolidBrush(Color.FromArgb(42, color.R, color.G, color.B));
                for (int s = 0; s < speckleCount; s++)
                {
                    double angle = Rng.NextDouble() * Math.PI * 2.0;
                    double rFrac = Rng.NextDouble() * Rng.NextDouble(); // quadratic bias toward center
                    float r = (float)(rFrac * radius);
                    float sx = cx + (float)(Math.Cos(angle) * r);
                    float sy = cy + (float)(Math.Sin(angle) * r);
                    g.FillEllipse(speckBrush, sx - dotSize * 0.5f, sy - dotSize * 0.5f, dotSize, dotSize);
                }
            }
        }

        private static void DrawWatercolor(Graphics g, Point from, Point to, Color color, int thickness)
        {
            float baseRadius = Math.Max(2f, thickness / 2f);
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            float step = Math.Max(2f, thickness * 0.24f);
            int steps = Math.Max(1, (int)MathF.Ceiling(dist / step));

            // Slightly deeper pigment colour for the characteristic watercolor wet edge
            Color edgeColor = Color.FromArgb(
                24,
                Math.Max(0, (int)(color.R * 0.82)),
                Math.Max(0, (int)(color.G * 0.82)),
                Math.Max(0, (int)(color.B * 0.82)));

            float edgeWidth = Math.Clamp(baseRadius * 0.14f, 1f, 3.5f);

            using var washBrush = new SolidBrush(Color.FromArgb(18, color.R, color.G, color.B));
            using var bleedBrush = new SolidBrush(Color.FromArgb(10, color.R, color.G, color.B));
            using var edgePen = new Pen(edgeColor, edgeWidth);

            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : (float)i / steps;
                float cx = from.X + dx * t;
                float cy = from.Y + dy * t;

                // Subtle organic wobble for hand-painted feel
                float jx = (float)((Rng.NextDouble() - 0.5) * baseRadius * 0.22);
                float jy = (float)((Rng.NextDouble() - 0.5) * baseRadius * 0.22);
                float rx = baseRadius * (float)(0.88 + Rng.NextDouble() * 0.26);
                float ry = baseRadius * (float)(0.88 + Rng.NextDouble() * 0.26);

                var mainRect = new RectangleF(cx + jx - rx, cy + jy - ry, rx * 2f, ry * 2f);
                g.FillEllipse(washBrush, mainRect);
                g.DrawEllipse(edgePen, mainRect);

                // Soft bleeding pigment lobes
                for (int lobe = 0; lobe < 2; lobe++)
                {
                    float lx = cx + (float)((Rng.NextDouble() - 0.5) * baseRadius * 0.6);
                    float ly = cy + (float)((Rng.NextDouble() - 0.5) * baseRadius * 0.6);
                    float lr = baseRadius * (float)(0.55 + Rng.NextDouble() * 0.5);
                    g.FillEllipse(bleedBrush, lx - lr, ly - lr, lr * 2f, lr * 2f);
                }
            }
        }

        /// <summary>
        /// Draws a deterministic miniature stroke preview of the given brush style inside a dropdown item.
        /// </summary>
        public static void DrawBrushPreview(Graphics g, Rectangle bounds, BrushType brushType, Color color)
        {
            if (bounds.Width <= 4 || bounds.Height <= 4)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // Ensure very dark colours remain visible on the dark Fluent dropdown background
            double lum = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255.0;
            Color previewColor = lum < 0.22
                ? Color.FromArgb(200, 210, 225)
                : color;

            float cy = bounds.Top + bounds.Height / 2f;
            float x1 = bounds.Left + 6f;
            float x2 = bounds.Right - 6f;
            float thickness = Math.Clamp(bounds.Height * 0.42f, 5f, 12f);

            switch (brushType)
            {
                case BrushType.Paintbrush:
                    using (var pen = new Pen(previewColor, Math.Max(3f, thickness * 0.65f))
                    {
                        StartCap = LineCap.Round,
                        EndCap = LineCap.Round
                    })
                    {
                        g.DrawBezier(
                            pen,
                            new PointF(x1, cy + 2f),
                            new PointF(x1 + (x2 - x1) * 0.33f, cy - 4f),
                            new PointF(x1 + (x2 - x1) * 0.66f, cy + 4f),
                            new PointF(x2, cy - 1f));
                    }
                    break;

                case BrushType.Airbrush:
                {
                    var rng = new Random(42); // deterministic so hover repaints never flicker
                    float r = thickness * 0.75f;
                    int steps = 14;
                    for (int i = 0; i <= steps; i++)
                    {
                        float t = (float)i / steps;
                        float cx = x1 + (x2 - x1) * t;
                        float py = cy + MathF.Sin(t * MathF.PI * 2f) * 2.5f;

                        using (var path = new GraphicsPath())
                        {
                            path.AddEllipse(cx - r, py - r, r * 2f, r * 2f);
                            using var pgb = new PathGradientBrush(path)
                            {
                                CenterPoint = new PointF(cx, py),
                                CenterColor = Color.FromArgb(70, previewColor),
                                SurroundColors = new[] { Color.FromArgb(0, previewColor) }
                            };
                            g.FillPath(pgb, path);
                        }

                        using var speckBrush = new SolidBrush(Color.FromArgb(120, previewColor));
                        for (int s = 0; s < 5; s++)
                        {
                            double ang = rng.NextDouble() * Math.PI * 2.0;
                            float sr = (float)(rng.NextDouble() * rng.NextDouble()) * r * 1.15f;
                            g.FillEllipse(speckBrush, cx + MathF.Cos((float)ang) * sr - 0.8f, py + MathF.Sin((float)ang) * sr - 0.8f, 1.6f, 1.6f);
                        }
                    }
                    break;
                }

                case BrushType.Watercolor:
                {
                    var rng = new Random(17);
                    float r = thickness * 0.68f;
                    Color edgeColor = Color.FromArgb(
                        95,
                        Math.Max(0, (int)(previewColor.R * 0.78)),
                        Math.Max(0, (int)(previewColor.G * 0.78)),
                        Math.Max(0, (int)(previewColor.B * 0.78)));

                    using var washBrush = new SolidBrush(Color.FromArgb(55, previewColor));
                    using var edgePen = new Pen(edgeColor, 1.2f);
                    int steps = 9;
                    for (int i = 0; i <= steps; i++)
                    {
                        float t = (float)i / steps;
                        float cx = x1 + (x2 - x1) * t + (float)(rng.NextDouble() - 0.5) * 2.5f;
                        float py = cy + MathF.Sin(t * MathF.PI * 2f) * 2f + (float)(rng.NextDouble() - 0.5) * 2f;
                        float rx = r * (float)(0.85 + rng.NextDouble() * 0.35);
                        float ry = r * (float)(0.75 + rng.NextDouble() * 0.35);
                        var rect = new RectangleF(cx - rx, py - ry, rx * 2f, ry * 2f);
                        g.FillEllipse(washBrush, rect);
                        g.DrawEllipse(edgePen, rect);
                    }
                    break;
                }
            }
        }

        /// <summary>
        /// Maps a brush size in pixels to a clean, monotonically increasing preview dot diameter for the size dropdown.
        /// </summary>
        public static int GetSizePreviewDiameter(int sizePx)
        {
            return sizePx switch
            {
                <= 2 => 2,
                <= 4 => 4,
                <= 8 => 8,
                <= 12 => 12,
                <= 20 => 16,
                <= 32 => 20,
                <= 48 => 24,
                <= 64 => 28,
                <= 96 => 32,
                <= 128 => 36,
                _ => 40
            };
        }
    }
}

