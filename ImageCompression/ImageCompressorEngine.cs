using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace LoselessImageCompression
{
    internal enum CompressionStatus
    {
        Waiting,
        Working,
        Compressed,
        KeptOriginal,
        Failed,
        Cancelled
    }

    internal sealed class CompressionResult
    {
        public CompressionStatus Status { get; set; }
        public long OriginalBytes { get; set; }
        public long OutputBytes { get; set; }
        public string OutputPath { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// The image work, kept apart from the window so it can run on a background thread.
    /// </summary>
    internal static class ImageCompressorEngine
    {
        public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".tif", ".tiff", ".bmp" };

        private const int ExifOrientationId = 0x0112;

        private static readonly ImageCodecInfo JpegCodec =
            ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

        public static bool IsSupported(string path)
        {
            var extension = Path.GetExtension(path);
            return !string.IsNullOrEmpty(extension) &&
                   SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
        }

        public static string FileDialogFilter
        {
            get { return "Images|" + string.Join(";", SupportedExtensions.Select(e => "*" + e)) + "|All files|*.*"; }
        }

        /// <summary>
        /// Expands dropped or picked paths: files are kept if supported, folders are searched
        /// (including subfolders) for supported files.
        /// </summary>
        public static List<string> ExpandPaths(IEnumerable<string> paths, out int skipped)
        {
            var result = new List<string>();
            skipped = 0;
            foreach (var path in paths)
            {
                if (Directory.Exists(path))
                {
                    IEnumerable<string> found;
                    try
                    {
                        found = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories).ToList();
                    }
                    catch (Exception)
                    {
                        skipped++;
                        continue;
                    }
                    result.AddRange(found.Where(IsSupported).OrderBy(f => f, StringComparer.OrdinalIgnoreCase));
                }
                else if (File.Exists(path) && IsSupported(path))
                {
                    result.Add(path);
                }
                else
                {
                    skipped++;
                }
            }
            return result;
        }

        /// <summary>
        /// Loads an image without locking the file, turns it the right way up using its EXIF
        /// orientation, and flattens any transparency onto white, ready for JPEG.
        /// </summary>
        public static Bitmap LoadForJpeg(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            using (var stream = new MemoryStream(bytes))
            using (var source = Image.FromStream(stream, true, true))
            {
                var orientation = GetOrientation(source);
                var flat = new Bitmap(source.Width, source.Height, PixelFormat.Format24bppRgb);
                try
                {
                    if (source.HorizontalResolution > 0 && source.VerticalResolution > 0)
                        flat.SetResolution(source.HorizontalResolution, source.VerticalResolution);

                    using (var g = Graphics.FromImage(flat))
                    {
                        g.Clear(Color.White);
                        g.CompositingMode = CompositingMode.SourceOver;
                        g.InterpolationMode = InterpolationMode.NearestNeighbor;
                        g.PixelOffsetMode = PixelOffsetMode.Half;
                        g.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height));
                    }

                    var flip = ToRotateFlip(orientation);
                    if (flip != RotateFlipType.RotateNoneFlipNone)
                        flat.RotateFlip(flip);

                    return flat;
                }
                catch
                {
                    flat.Dispose();
                    throw;
                }
            }
        }

        public static byte[] EncodeJpeg(Image image, int quality)
        {
            quality = Math.Max(1, Math.Min(100, quality));
            using (var parameters = new EncoderParameters(1))
            using (var stream = new MemoryStream())
            {
                parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);
                image.Save(stream, JpegCodec, parameters);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Compresses one file into the output folder. Never overwrites an existing file: if the
        /// name is taken, " (2)", " (3)" and so on are added.
        /// </summary>
        public static CompressionResult CompressFile(string inputPath, string outputFolder, int quality)
        {
            var result = new CompressionResult();
            try
            {
                result.OriginalBytes = new FileInfo(inputPath).Length;

                byte[] jpeg;
                using (var bitmap = LoadForJpeg(inputPath))
                {
                    jpeg = EncodeJpeg(bitmap, quality);
                }

                Directory.CreateDirectory(outputFolder);

                if (jpeg.LongLength < result.OriginalBytes)
                {
                    var outputPath = GetFreePath(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".jpg");
                    File.WriteAllBytes(outputPath, jpeg);
                    result.Status = CompressionStatus.Compressed;
                    result.OutputPath = outputPath;
                    result.OutputBytes = jpeg.LongLength;
                }
                else
                {
                    var outputPath = GetFreePath(outputFolder, Path.GetFileName(inputPath));
                    File.Copy(inputPath, outputPath, false);
                    result.Status = CompressionStatus.KeptOriginal;
                    result.OutputPath = outputPath;
                    result.OutputBytes = result.OriginalBytes;
                    result.Message = "Already smaller than a compressed copy";
                }
            }
            catch (Exception ex)
            {
                result.Status = CompressionStatus.Failed;
                result.Message = DescribeError(ex);
            }
            return result;
        }

        public static string DescribeError(Exception ex)
        {
            if (ex is FileNotFoundException || ex is DirectoryNotFoundException)
                return "File not found";
            if (ex is UnauthorizedAccessException)
                return "No permission to read or save here";
            if (ex is OutOfMemoryException || ex is ArgumentException || ex is ExternalException)
                return "Can't read this image";
            if (ex is PathTooLongException)
                return "Path is too long";
            if (ex is IOException)
                return ex.Message.Trim();
            return "Unexpected error: " + ex.Message.Trim();
        }

        public static string GetFreePath(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                return path;

            var name = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            for (int i = 2; ; i++)
            {
                path = Path.Combine(folder, name + " (" + i + ")" + extension);
                if (!File.Exists(path))
                    return path;
            }
        }

        public static string FormatSize(long bytes)
        {
            if (bytes < 1024)
                return bytes + " B";
            double value = bytes / 1024.0;
            if (value < 1024)
                return value.ToString(value < 10 ? "0.0" : "0") + " KB";
            value /= 1024.0;
            if (value < 1024)
                return value.ToString("0.0") + " MB";
            value /= 1024.0;
            return value.ToString("0.00") + " GB";
        }

        public static int PercentSaved(long before, long after)
        {
            if (before <= 0 || after >= before)
                return 0;
            return (int)Math.Round((before - after) * 100.0 / before);
        }

        private static int GetOrientation(Image image)
        {
            try
            {
                if (Array.IndexOf(image.PropertyIdList, ExifOrientationId) < 0)
                    return 1;
                var item = image.GetPropertyItem(ExifOrientationId);
                if (item.Value == null || item.Value.Length < 2)
                    return 1;
                return BitConverter.ToUInt16(item.Value, 0);
            }
            catch (Exception)
            {
                return 1;
            }
        }

        private static RotateFlipType ToRotateFlip(int orientation)
        {
            switch (orientation)
            {
                case 2: return RotateFlipType.RotateNoneFlipX;
                case 3: return RotateFlipType.Rotate180FlipNone;
                case 4: return RotateFlipType.Rotate180FlipX;
                case 5: return RotateFlipType.Rotate90FlipX;
                case 6: return RotateFlipType.Rotate90FlipNone;
                case 7: return RotateFlipType.Rotate270FlipX;
                case 8: return RotateFlipType.Rotate270FlipNone;
                default: return RotateFlipType.RotateNoneFlipNone;
            }
        }
    }
}
