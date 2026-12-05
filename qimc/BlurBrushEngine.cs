using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace qimc
{
    /// <summary>
    /// Fast, feathered circular pixel-blur brush supporting both uniform Gaussian-like blur
    /// and edge-preserving selective/threshold blur.
    /// </summary>
    public static class BlurBrushEngine
    {
        /// <summary>
        /// Applies a blurred brush stroke segment between <paramref name="from"/> and <paramref name="to"/>
        /// onto <paramref name="workingBitmap"/> and writes the blurred pixels (with feathered alpha)
        /// into <paramref name="overlayBitmap"/> so untouched pixels of the 16-bit MagickImage remain lossless.
        /// </summary>
        public static void ApplyBlurStroke(
            Bitmap workingBitmap,
            Bitmap overlayBitmap,
            Point from,
            Point to,
            int diameterPx,
            int strength,
            int thresholdPct)
        {
            if (workingBitmap == null || overlayBitmap == null)
                return;

            int radius = Math.Clamp(diameterPx / 2, 2, 150);
            int kernelRadius = Math.Clamp(strength, 1, 25);
            thresholdPct = Math.Clamp(thresholdPct, 1, 100);

            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            float step = Math.Max(4f, radius * 0.45f);
            int steps = Math.Max(1, (int)MathF.Ceiling(dist / step));

            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : (float)i / steps;
                int cx = (int)MathF.Round(from.X + dx * t);
                int cy = (int)MathF.Round(from.Y + dy * t);
                ApplyCircularBlurDab(workingBitmap, overlayBitmap, cx, cy, radius, kernelRadius, thresholdPct);
            }
        }

        private static void ApplyCircularBlurDab(
            Bitmap workingBitmap,
            Bitmap overlayBitmap,
            int cx,
            int cy,
            int brushRadius,
            int kernelRadius,
            int thresholdPct)
        {
            int imgW = workingBitmap.Width;
            int imgH = workingBitmap.Height;

            // Circle bounds clamped to image
            int cLeft = Math.Max(0, cx - brushRadius);
            int cTop = Math.Max(0, cy - brushRadius);
            int cRight = Math.Min(imgW - 1, cx + brushRadius);
            int cBottom = Math.Min(imgH - 1, cy + brushRadius);
            if (cLeft > cRight || cTop > cBottom)
                return;

            // Padded ROI for blur kernel reads
            int rLeft = Math.Max(0, cLeft - kernelRadius);
            int rTop = Math.Max(0, cTop - kernelRadius);
            int rRight = Math.Min(imgW - 1, cRight + kernelRadius);
            int rBottom = Math.Min(imgH - 1, cBottom + kernelRadius);

            int roiW = rRight - rLeft + 1;
            int roiH = rBottom - rTop + 1;
            var roiRect = new Rectangle(rLeft, rTop, roiW, roiH);

            var workData = workingBitmap.LockBits(roiRect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            var overData = overlayBitmap.LockBits(roiRect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                int wStride = workData.Stride;
                int oStride = overData.Stride;
                byte[] src = new byte[wStride * roiH];
                byte[] dst = new byte[wStride * roiH];
                byte[] over = new byte[oStride * roiH];

                Marshal.Copy(workData.Scan0, src, 0, src.Length);
                Buffer.BlockCopy(src, 0, dst, 0, src.Length);
                Marshal.Copy(overData.Scan0, over, 0, over.Length);

                byte[] blurred = thresholdPct >= 100
                    ? ComputeFastSeparableBlur(src, roiW, roiH, wStride, kernelRadius)
                    : ComputeSelectiveThresholdBlur(src, roiW, roiH, wStride, cLeft - rLeft, cTop - rTop, cRight - rLeft, cBottom - rTop, kernelRadius, thresholdPct);

                float rSq = brushRadius * (float)brushRadius;
                float innerR = brushRadius * 0.72f;
                float featherSpan = Math.Max(1f, brushRadius - innerR);

                int relCx = cx - rLeft;
                int relCy = cy - rTop;

                for (int y = cTop - rTop; y <= cBottom - rTop; y++)
                {
                    int dy = y - relCy;
                    int dySq = dy * dy;
                    int wRow = y * wStride;
                    int oRow = y * oStride;

                    for (int x = cLeft - rLeft; x <= cRight - rLeft; x++)
                    {
                        int dx = x - relCx;
                        float dSq = dx * dx + dySq;
                        if (dSq > rSq)
                            continue;

                        float d = MathF.Sqrt(dSq);
                        float weight = d <= innerR
                            ? 1f
                            : Math.Clamp(1f - (d - innerR) / featherSpan, 0f, 1f);
                        // Smoothstep falloff for soft natural edges
                        weight = weight * weight * (3f - 2f * weight);

                        int wIdx = wRow + x * 4;
                        int oIdx = oRow + x * 4;

                        byte bb = blurred[wIdx];
                        byte bg = blurred[wIdx + 1];
                        byte br = blurred[wIdx + 2];

                        // Blend blurred pixel into working bitmap
                        dst[wIdx] = (byte)Math.Clamp((int)MathF.Round(src[wIdx] + (bb - src[wIdx]) * weight), 0, 255);
                        dst[wIdx + 1] = (byte)Math.Clamp((int)MathF.Round(src[wIdx + 1] + (bg - src[wIdx + 1]) * weight), 0, 255);
                        dst[wIdx + 2] = (byte)Math.Clamp((int)MathF.Round(src[wIdx + 2] + (br - src[wIdx + 2]) * weight), 0, 255);
                        dst[wIdx + 3] = 255;

                        // Record feathered blurred pixels on the transparent overlay layer
                        byte newAlpha = (byte)Math.Clamp((int)MathF.Round(weight * 255f), 0, 255);
                        byte existingAlpha = over[oIdx + 3];
                        byte mergedAlpha = Math.Max(existingAlpha, newAlpha);

                        over[oIdx] = dst[wIdx];
                        over[oIdx + 1] = dst[wIdx + 1];
                        over[oIdx + 2] = dst[wIdx + 2];
                        over[oIdx + 3] = mergedAlpha;
                    }
                }

                Marshal.Copy(dst, 0, workData.Scan0, dst.Length);
                Marshal.Copy(over, 0, overData.Scan0, over.Length);
            }
            finally
            {
                workingBitmap.UnlockBits(workData);
                overlayBitmap.UnlockBits(overData);
            }
        }

        /// <summary>
        /// 2-pass separable box blur (approximates smooth Gaussian blur in O(W*H) independent of kernel size).
        /// </summary>
        private static byte[] ComputeFastSeparableBlur(byte[] src, int width, int height, int stride, int radius)
        {
            byte[] pass1 = new byte[src.Length];
            byte[] pass2 = new byte[src.Length];
            Buffer.BlockCopy(src, 0, pass1, 0, src.Length);

            BoxBlurHorizontal(src, pass1, width, height, stride, radius);
            BoxBlurVertical(pass1, pass2, width, height, stride, radius);
            BoxBlurHorizontal(pass2, pass1, width, height, stride, radius);
            BoxBlurVertical(pass1, pass2, width, height, stride, radius);
            return pass2;
        }

        private static void BoxBlurHorizontal(byte[] src, byte[] dst, int width, int height, int stride, int radius)
        {
            for (int y = 0; y < height; y++)
            {
                int row = y * stride;
                int sumB = 0, sumG = 0, sumR = 0, count = 0;

                for (int x = 0; x <= Math.Min(radius, width - 1); x++)
                {
                    int idx = row + x * 4;
                    sumB += src[idx];
                    sumG += src[idx + 1];
                    sumR += src[idx + 2];
                    count++;
                }

                for (int x = 0; x < width; x++)
                {
                    int outIdx = row + x * 4;
                    dst[outIdx] = (byte)(sumB / count);
                    dst[outIdx + 1] = (byte)(sumG / count);
                    dst[outIdx + 2] = (byte)(sumR / count);
                    dst[outIdx + 3] = 255;

                    int addX = x + radius + 1;
                    if (addX < width)
                    {
                        int idx = row + addX * 4;
                        sumB += src[idx];
                        sumG += src[idx + 1];
                        sumR += src[idx + 2];
                        count++;
                    }

                    int remX = x - radius;
                    if (remX >= 0)
                    {
                        int idx = row + remX * 4;
                        sumB -= src[idx];
                        sumG -= src[idx + 1];
                        sumR -= src[idx + 2];
                        count--;
                    }
                }
            }
        }

        private static void BoxBlurVertical(byte[] src, byte[] dst, int width, int height, int stride, int radius)
        {
            for (int x = 0; x < width; x++)
            {
                int col = x * 4;
                int sumB = 0, sumG = 0, sumR = 0, count = 0;

                for (int y = 0; y <= Math.Min(radius, height - 1); y++)
                {
                    int idx = y * stride + col;
                    sumB += src[idx];
                    sumG += src[idx + 1];
                    sumR += src[idx + 2];
                    count++;
                }

                for (int y = 0; y < height; y++)
                {
                    int outIdx = y * stride + col;
                    dst[outIdx] = (byte)(sumB / count);
                    dst[outIdx + 1] = (byte)(sumG / count);
                    dst[outIdx + 2] = (byte)(sumR / count);
                    dst[outIdx + 3] = 255;

                    int addY = y + radius + 1;
                    if (addY < height)
                    {
                        int idx = addY * stride + col;
                        sumB += src[idx];
                        sumG += src[idx + 1];
                        sumR += src[idx + 2];
                        count++;
                    }

                    int remY = y - radius;
                    if (remY >= 0)
                    {
                        int idx = remY * stride + col;
                        sumB -= src[idx];
                        sumG -= src[idx + 1];
                        sumR -= src[idx + 2];
                        count--;
                    }
                }
            }
        }

        /// <summary>
        /// Edge-preserving selective/threshold blur: averages only neighbor pixels whose tonal difference
        /// from the center pixel is within <paramref name="thresholdPct"/>% (preserving sharp edges).
        /// </summary>
        private static byte[] ComputeSelectiveThresholdBlur(
            byte[] src,
            int width,
            int height,
            int stride,
            int xStart,
            int yStart,
            int xEnd,
            int yEnd,
            int radius,
            int thresholdPct)
        {
            byte[] result = new byte[src.Length];
            Buffer.BlockCopy(src, 0, result, 0, src.Length);

            int maxDiff = Math.Max(1, (int)Math.Round(thresholdPct / 100.0 * 255.0));
            // Keep neighborhood sampling fast even for large strengths
            int sampleStep = Math.Max(1, radius / 4);

            for (int y = yStart; y <= yEnd; y++)
            {
                int row = y * stride;
                int kyMin = Math.Max(0, y - radius);
                int kyMax = Math.Min(height - 1, y + radius);

                for (int x = xStart; x <= xEnd; x++)
                {
                    int cIdx = row + x * 4;
                    int cb = src[cIdx];
                    int cg = src[cIdx + 1];
                    int cr = src[cIdx + 2];

                    int kxMin = Math.Max(0, x - radius);
                    int kxMax = Math.Min(width - 1, x + radius);

                    int sumB = cb, sumG = cg, sumR = cr, count = 1;

                    for (int ky = kyMin; ky <= kyMax; ky += sampleStep)
                    {
                        int kRow = ky * stride;
                        for (int kx = kxMin; kx <= kxMax; kx += sampleStep)
                        {
                            int nIdx = kRow + kx * 4;
                            int nb = src[nIdx];
                            int ng = src[nIdx + 1];
                            int nr = src[nIdx + 2];

                            if (Math.Abs(nb - cb) <= maxDiff &&
                                Math.Abs(ng - cg) <= maxDiff &&
                                Math.Abs(nr - cr) <= maxDiff)
                            {
                                sumB += nb;
                                sumG += ng;
                                sumR += nr;
                                count++;
                            }
                        }
                    }

                    result[cIdx] = (byte)(sumB / count);
                    result[cIdx + 1] = (byte)(sumG / count);
                    result[cIdx + 2] = (byte)(sumR / count);
                    result[cIdx + 3] = 255;
                }
            }

            return result;
        }

        /// <summary>
        /// Applies a grid-aligned circular Pixelate / Mosaic brush stroke segment onto <paramref name="overlayBitmap"/>,
        /// sampling average block colours from <paramref name="sourceBitmap"/> so overlapping strokes stay crisp and aligned.
        /// </summary>
        public static void ApplyPixelateStroke(
            Bitmap sourceBitmap,
            Bitmap overlayBitmap,
            Point from,
            Point to,
            int diameterPx,
            int blockSize)
        {
            if (sourceBitmap == null || overlayBitmap == null)
                return;

            int radius = Math.Clamp(diameterPx / 2, 2, 150);
            blockSize = Math.Clamp(blockSize, 4, 80);

            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            float step = Math.Max(4f, radius * 0.4f);
            int steps = Math.Max(1, (int)MathF.Ceiling(dist / step));

            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : (float)i / steps;
                int cx = (int)MathF.Round(from.X + dx * t);
                int cy = (int)MathF.Round(from.Y + dy * t);
                ApplyCircularPixelateDab(sourceBitmap, overlayBitmap, cx, cy, radius, blockSize);
            }
        }

        private static void ApplyCircularPixelateDab(
            Bitmap sourceBitmap,
            Bitmap overlayBitmap,
            int cx,
            int cy,
            int brushRadius,
            int blockSize)
        {
            int imgW = sourceBitmap.Width;
            int imgH = sourceBitmap.Height;

            int cLeft = Math.Max(0, cx - brushRadius);
            int cTop = Math.Max(0, cy - brushRadius);
            int cRight = Math.Min(imgW - 1, cx + brushRadius);
            int cBottom = Math.Min(imgH - 1, cy + brushRadius);
            if (cLeft > cRight || cTop > cBottom)
                return;

            // Snap ROI to blockSize grid boundaries so every block computes its exact full average
            int gLeft = (cLeft / blockSize) * blockSize;
            int gTop = (cTop / blockSize) * blockSize;
            int gRight = Math.Min(imgW - 1, ((cRight / blockSize) + 1) * blockSize - 1);
            int gBottom = Math.Min(imgH - 1, ((cBottom / blockSize) + 1) * blockSize - 1);

            int roiW = gRight - gLeft + 1;
            int roiH = gBottom - gTop + 1;
            var roiRect = new Rectangle(gLeft, gTop, roiW, roiH);

            var srcData = sourceBitmap.LockBits(roiRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var overData = overlayBitmap.LockBits(roiRect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                int sStride = srcData.Stride;
                int oStride = overData.Stride;
                byte[] src = new byte[sStride * roiH];
                byte[] over = new byte[oStride * roiH];

                Marshal.Copy(srcData.Scan0, src, 0, src.Length);
                Marshal.Copy(overData.Scan0, over, 0, over.Length);

                float rSq = brushRadius * (float)brushRadius;

                for (int by = gTop; by <= gBottom; by += blockSize)
                {
                    int byEnd = Math.Min(gBottom, by + blockSize - 1);
                    for (int bx = gLeft; bx <= gRight; bx += blockSize)
                    {
                        int bxEnd = Math.Min(gRight, bx + blockSize - 1);

                        // Skip blocks completely outside the circle
                        float nearestX = Math.Clamp(cx, bx, bxEnd);
                        float nearestY = Math.Clamp(cy, by, byEnd);
                        float ndx = nearestX - cx;
                        float ndy = nearestY - cy;
                        if (ndx * ndx + ndy * ndy > rSq)
                            continue;

                        // Compute average colour of this mosaic block
                        long sumB = 0, sumG = 0, sumR = 0;
                        int count = 0;
                        for (int y = by; y <= byEnd; y++)
                        {
                            int row = (y - gTop) * sStride;
                            for (int x = bx; x <= bxEnd; x++)
                            {
                                int idx = row + (x - gLeft) * 4;
                                sumB += src[idx];
                                sumG += src[idx + 1];
                                sumR += src[idx + 2];
                                count++;
                            }
                        }

                        if (count == 0)
                            continue;

                        byte avgB = (byte)(sumB / count);
                        byte avgG = (byte)(sumG / count);
                        byte avgR = (byte)(sumR / count);

                        // Fill pixels of this block that fall inside the brush circle
                        for (int y = by; y <= byEnd; y++)
                        {
                            int dy = y - cy;
                            int dySq = dy * dy;
                            int oRow = (y - gTop) * oStride;

                            for (int x = bx; x <= bxEnd; x++)
                            {
                                int dx = x - cx;
                                if (dx * dx + dySq > rSq)
                                    continue;

                                int oIdx = oRow + (x - gLeft) * 4;
                                over[oIdx] = avgB;
                                over[oIdx + 1] = avgG;
                                over[oIdx + 2] = avgR;
                                over[oIdx + 3] = 255;
                            }
                        }
                    }
                }

                Marshal.Copy(over, 0, overData.Scan0, over.Length);
            }
            finally
            {
                sourceBitmap.UnlockBits(srcData);
                overlayBitmap.UnlockBits(overData);
            }
        }
    }
}

