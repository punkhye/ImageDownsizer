using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class ImageDownscaler
    {
        public enum Mode { Sequential, Parallel }

       
        public static Bitmap DownscaleWeightedAverage(
            Bitmap input,
            double percent,
            Mode mode,
            IProgress<int> progress,
            CancellationToken token)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (percent <= 0 || percent > 100)
                throw new ArgumentOutOfRangeException(nameof(percent), "Percent must be in (0..100].");

            double scale = percent / 100.0;
            int outW = Math.Max(1, (int)Math.Round(input.Width * scale));
            int outH = Math.Max(1, (int)Math.Round(input.Height * scale));

             var src32 = Ensure32bppArgb(input);
            var dst = new Bitmap(outW, outH, PixelFormat.Format32bppArgb);

            var srcRect = new Rectangle(0, 0, src32.Width, src32.Height);
            var dstRect = new Rectangle(0, 0, dst.Width, dst.Height);

            BitmapData srcData = null;
            BitmapData dstData = null;

            try
            {
                srcData = src32.LockBits(srcRect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                dstData = dst.LockBits(dstRect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

                unsafe
                {
                    byte* srcBase = (byte*)srcData.Scan0;
                    byte* dstBase = (byte*)dstData.Scan0;
                    int srcStride = srcData.Stride;
                    int dstStride = dstData.Stride;

                    double xScale = (double)src32.Width / outW;
                    double yScale = (double)src32.Height / outH;

                    Action<int> processRow = y =>
                    {
                        token.ThrowIfCancellationRequested();

                        double srcY0 = y * yScale;
                        double srcY1 = (y + 1) * yScale;

                        int y0i = (int)Math.Floor(srcY0);
                        int y1i = (int)Math.Ceiling(srcY1);
                        if (y0i < 0) y0i = 0;
                        if (y1i > src32.Height) y1i = src32.Height;

                        byte* dstRow = dstBase + y * dstStride;

                        for (int x = 0; x < outW; x++)
                        {
                            double srcX0 = x * xScale;
                            double srcX1 = (x + 1) * xScale;

                            int x0i = (int)Math.Floor(srcX0);
                            int x1i = (int)Math.Ceiling(srcX1);
                            if (x0i < 0) x0i = 0;
                            if (x1i > src32.Width) x1i = src32.Width;

                            double sumW = 0.0;
                            double sumB = 0.0, sumG = 0.0, sumR = 0.0, sumA = 0.0;

                            for (int sy = y0i; sy < y1i; sy++)
                            {
                                double oy0 = Math.Max(srcY0, sy);
                                double oy1 = Math.Min(srcY1, sy + 1);
                                double wy = oy1 - oy0;
                                if (wy <= 0) continue;

                                byte* srcRow = srcBase + sy * srcStride;

                                for (int sx = x0i; sx < x1i; sx++)
                                {
                                    double ox0 = Math.Max(srcX0, sx);
                                    double ox1 = Math.Min(srcX1, sx + 1);
                                    double wx = ox1 - ox0;
                                    if (wx <= 0) continue;

                                    double w = wx * wy;
                                    sumW += w;

                                    byte* p = srcRow + sx * 4; 
                                    sumB += p[0] * w;
                                    sumG += p[1] * w;
                                    sumR += p[2] * w;
                                    sumA += p[3] * w;
                                }
                            }

                            if (sumW <= 0) sumW = 1;

                            int b = (int)Math.Round(sumB / sumW);
                            int g = (int)Math.Round(sumG / sumW);
                            int r = (int)Math.Round(sumR / sumW);
                            int a = (int)Math.Round(sumA / sumW);

                            if (b < 0) b = 0; if (b > 255) b = 255;
                            if (g < 0) g = 0; if (g > 255) g = 255;
                            if (r < 0) r = 0; if (r > 255) r = 255;
                            if (a < 0) a = 0; if (a > 255) a = 255;

                            byte* d = dstRow + x * 4;
                            d[0] = (byte)b;
                            d[1] = (byte)g;
                            d[2] = (byte)r;
                            d[3] = (byte)a;
                        }
                    };

                    if (mode == Mode.Sequential)
                    {
                        for (int y = 0; y < outH; y++)
                        {
                            processRow(y);
                            progress?.Report((int)Math.Round(100.0 * (y + 1) / outH));
                        }
                    }
                    else
                    {
                        int done = 0;
                        object gate = new object();

                        var options = new ParallelOptions
                        {
                            CancellationToken = token,
                            MaxDegreeOfParallelism = Environment.ProcessorCount
                        };

                        Parallel.For(0, outH, options, y =>
                        {
                            processRow(y);
                            int c;
                            lock (gate) c = ++done;

                            
                            if (c == outH || c % Math.Max(1, outH / 100) == 0)
                                progress?.Report((int)Math.Round(100.0 * c / outH));
                        });
                    }
                }

                return dst;
            }
            catch
            {
                dst.Dispose();
                throw;
            }
            finally
            {
                if (srcData != null) src32.UnlockBits(srcData);
                if (dstData != null) dst.UnlockBits(dstData);
            }
        }

        private static Bitmap Ensure32bppArgb(Bitmap input)
        {
            if (input.PixelFormat == PixelFormat.Format32bppArgb)
                return (Bitmap)input.Clone();

            var bmp = new Bitmap(input.Width, input.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.DrawImage(input, new Rectangle(0, 0, bmp.Width, bmp.Height));
            }
            return bmp;
        }
    }
}
