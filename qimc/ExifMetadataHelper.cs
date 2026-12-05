using ImageMagick;
using System.Globalization;
using System.Text;

namespace qimc
{
    internal sealed record ExifDisplayRow(string Category, string FriendlyName, string RawTagName, string FormattedValue);

    internal sealed record ExifSummary(
        string CameraName,
        string LensName,
        string DateTaken,
        string Aperture,
        string ShutterSpeed,
        string Iso,
        string FocalLength);

    /// <summary>
    /// Extracts human-readable photography summaries, friendly tag labels, categories,
    /// and decoded EXIF values (e.g., f-stops, shutter fractions, orientation, flash, metering).
    /// </summary>
    internal static class ExifMetadataHelper
    {
        public static readonly string[] Categories =
        {
            "All", "Camera", "Exposure", "Image", "Date & Time", "GPS", "Other"
        };

        public static ExifSummary ExtractSummary(IExifProfile profile)
        {
            if (profile == null)
                return new ExifSummary(null, null, null, "—", "—", "—", "—");

            string make = profile.GetValue(ExifTag.Make)?.Value?.Trim();
            string model = profile.GetValue(ExifTag.Model)?.Value?.Trim();
            string camera = CombineCameraName(make, model);

            string lens = profile.GetValue(ExifTag.LensModel)?.Value?.Trim();
            if (string.IsNullOrWhiteSpace(lens))
            {
                lens = profile.GetValue(ExifTag.LensMake)?.Value?.Trim();
            }

            string rawDate = profile.GetValue(ExifTag.DateTimeOriginal)?.Value
                             ?? profile.GetValue(ExifTag.DateTimeDigitized)?.Value
                             ?? profile.GetValue(ExifTag.DateTime)?.Value;
            string dateTaken = FormatExifDate(rawDate);

            string aperture = FormatAperture(profile.GetValue(ExifTag.FNumber)?.Value);
            string shutter = FormatShutterSpeed(profile.GetValue(ExifTag.ExposureTime)?.Value);

            string iso = "—";
            var isoVal = profile.GetValue(ExifTag.ISOSpeedRatings)?.Value;
            if (isoVal != null && isoVal.Length > 0 && isoVal[0] > 0)
            {
                iso = $"ISO {isoVal[0]}";
            }
            else
            {
                var isoSpeed = profile.GetValue(ExifTag.ISOSpeed)?.Value;
                if (isoSpeed.HasValue && isoSpeed.Value > 0)
                {
                    iso = $"ISO {isoSpeed.Value}";
                }
            }

            string focal = FormatFocalLength(
                profile.GetValue(ExifTag.FocalLength)?.Value,
                profile.GetValue(ExifTag.FocalLengthIn35mmFilm)?.Value);

            return new ExifSummary(camera, lens, dateTaken, aperture, shutter, iso, focal);
        }

        public static List<ExifDisplayRow> BuildDisplayRows(IExifProfile profile, bool hasGps, GpsLocation gpsLocation)
        {
            var rows = new List<ExifDisplayRow>();

            if (hasGps && gpsLocation != null)
            {
                rows.Add(new ExifDisplayRow("GPS", "GPS Coordinates (Decimal)", "GPSCoordinates", gpsLocation.DecimalPair));
                rows.Add(new ExifDisplayRow("GPS", "Google Maps Link", "GoogleMapsUrl", gpsLocation.GoogleMapsUrl));
            }

            if (profile != null)
            {
                foreach (var val in profile.Values)
                {
                    string rawName = val.Tag.ToString();
                    string category = CategorizeTag(rawName);
                    string friendly = ToFriendlyTagName(rawName);
                    string formatted = FormatExifValue(val, rawName);

                    if (!string.IsNullOrWhiteSpace(formatted))
                    {
                        rows.Add(new ExifDisplayRow(category, friendly, rawName, formatted));
                    }
                }
            }

            // Sort by logical category order, then friendly name
            return rows
                .OrderBy(r => Array.IndexOf(Categories, r.Category) is int idx && idx >= 0 ? idx : 99)
                .ThenBy(r => r.FriendlyName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string CombineCameraName(string make, string model)
        {
            if (string.IsNullOrWhiteSpace(make) && string.IsNullOrWhiteSpace(model))
                return null;
            if (string.IsNullOrWhiteSpace(make))
                return model;
            if (string.IsNullOrWhiteSpace(model))
                return make;

            // Avoid "Canon Canon EOS R5" duplication
            if (model.StartsWith(make, StringComparison.OrdinalIgnoreCase))
                return model;

            return $"{make} {model}";
        }

        private static string FormatExifDate(string exifDate)
        {
            if (string.IsNullOrWhiteSpace(exifDate))
                return null;

            string cleaned = exifDate.Trim();
            if (DateTime.TryParseExact(cleaned, "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            {
                return dt.ToString("dd MMM yyyy, HH:mm", CultureInfo.CurrentCulture);
            }
            return cleaned;
        }

        private static string FormatAperture(Rational? fNumber)
        {
            if (!fNumber.HasValue || fNumber.Value.Denominator == 0)
                return "—";

            double f = fNumber.Value.ToDouble();
            if (f <= 0 || double.IsNaN(f) || double.IsInfinity(f))
                return "—";

            return $"f/{f.ToString("0.#", CultureInfo.InvariantCulture)}";
        }

        private static string FormatShutterSpeed(Rational? exposure)
        {
            if (!exposure.HasValue || exposure.Value.Denominator == 0)
                return "—";

            double sec = exposure.Value.ToDouble();
            if (sec <= 0 || double.IsNaN(sec) || double.IsInfinity(sec))
                return "—";

            if (sec < 1.0)
            {
                double denom = Math.Round(1.0 / sec);
                if (denom >= 2)
                    return $"1/{(int)denom} s";
            }

            return $"{sec.ToString("0.##", CultureInfo.InvariantCulture)} s";
        }

        private static string FormatFocalLength(Rational? focal, ushort? focal35mm)
        {
            if (!focal.HasValue || focal.Value.Denominator == 0)
            {
                return focal35mm.HasValue && focal35mm.Value > 0
                    ? $"{focal35mm.Value} mm (35mm eq.)"
                    : "—";
            }

            double mm = focal.Value.ToDouble();
            if (mm <= 0 || double.IsNaN(mm) || double.IsInfinity(mm))
                return "—";

            string primary = $"{mm.ToString("0.#", CultureInfo.InvariantCulture)} mm";
            if (focal35mm.HasValue && focal35mm.Value > 0 && Math.Abs(focal35mm.Value - mm) >= 1.0)
            {
                return $"{primary} ({focal35mm.Value} mm eq.)";
            }
            return primary;
        }

        private static string CategorizeTag(string tagName)
        {
            if (tagName.StartsWith("GPS", StringComparison.OrdinalIgnoreCase))
                return "GPS";

            if (tagName.Contains("DateTime", StringComparison.OrdinalIgnoreCase) ||
                tagName.Contains("OffsetTime", StringComparison.OrdinalIgnoreCase) ||
                tagName.Contains("SubsecTime", StringComparison.OrdinalIgnoreCase))
                return "Date & Time";

            if (tagName is "Make" or "Model" or "Software" or "Artist" or "Copyright" or "HostComputer" or "CameraOwnerName" or "BodySerialNumber"
                || tagName.StartsWith("Lens", StringComparison.OrdinalIgnoreCase))
                return "Camera";

            if (tagName is "ExposureTime" or "FNumber" or "ISOSpeedRatings" or "ISOSpeed" or "PhotographicSensitivity"
                or "ExposureProgram" or "ExposureMode" or "ExposureBiasValue" or "ShutterSpeedValue" or "ApertureValue"
                or "BrightnessValue" or "MaxApertureValue" or "MeteringMode" or "LightSource" or "Flash"
                or "FocalLength" or "FocalLengthIn35mmFilm" or "WhiteBalance" or "DigitalZoomRatio"
                or "SceneCaptureType" or "GainControl" or "Contrast" or "Saturation" or "Sharpness")
                return "Exposure";

            if (tagName is "ImageWidth" or "ImageLength" or "PixelXDimension" or "PixelYDimension"
                or "Orientation" or "XResolution" or "YResolution" or "ResolutionUnit" or "ColorSpace"
                or "BitsPerSample" or "Compression" or "PhotometricInterpretation" or "SamplesPerPixel"
                or "YCbCrPositioning" or "YCbCrSubSampling" or "ExifVersion" or "FlashpixVersion")
                return "Image";

            return "Other";
        }

        private static string ToFriendlyTagName(string rawTag)
        {
            return rawTag switch
            {
                "DateTimeOriginal" => "Date Taken",
                "DateTimeDigitized" => "Date Digitized",
                "DateTime" => "Date Modified",
                "FNumber" => "Aperture (F-Number)",
                "ExposureTime" => "Shutter Speed",
                "ISOSpeedRatings" or "PhotographicSensitivity" => "ISO Speed",
                "FocalLengthIn35mmFilm" => "Focal Length (35mm eq.)",
                "ExposureBiasValue" => "Exposure Bias",
                "PixelXDimension" => "EXIF Width",
                "PixelYDimension" => "EXIF Height",
                "XResolution" => "Horizontal Resolution",
                "YResolution" => "Vertical Resolution",
                "GPSLatitude" => "GPS Latitude",
                "GPSLatitudeRef" => "GPS Latitude Ref",
                "GPSLongitude" => "GPS Longitude",
                "GPSLongitudeRef" => "GPS Longitude Ref",
                "GPSAltitude" => "GPS Altitude",
                "GPSAltitudeRef" => "GPS Altitude Ref",
                "GPSTimestamp" => "GPS Timestamp",
                "GPSDateStamp" => "GPS Date",
                _ => SplitPascalCase(rawTag)
            };
        }

        private static string SplitPascalCase(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var sb = new StringBuilder(input.Length + 8);
            sb.Append(input[0]);
            for (int i = 1; i < input.Length; i++)
            {
                char prev = input[i - 1];
                char curr = input[i];
                bool nextIsLower = i + 1 < input.Length && char.IsLower(input[i + 1]);

                if (char.IsUpper(curr) && (char.IsLower(prev) || (char.IsUpper(prev) && nextIsLower)))
                {
                    sb.Append(' ');
                }
                else if (char.IsDigit(curr) && char.IsLetter(prev))
                {
                    sb.Append(' ');
                }
                sb.Append(curr);
            }
            return sb.ToString();
        }

        private static string FormatExifValue(IExifValue value, string tagName)
        {
            object raw = value.GetValue();
            if (raw == null)
                return string.Empty;

            // Friendly photography decodings for the most common EXIF tags
            if (tagName == "FNumber" && raw is Rational fRat)
                return FormatAperture(fRat);

            if (tagName == "ExposureTime" && raw is Rational expRat)
                return FormatShutterSpeed(expRat);

            if (tagName == "FocalLength" && raw is Rational flRat && flRat.Denominator != 0)
                return $"{flRat.ToDouble().ToString("0.#", CultureInfo.InvariantCulture)} mm";

            if (tagName == "FocalLengthIn35mmFilm" && raw is ushort fl35)
                return $"{fl35} mm";

            if (tagName == "ExposureBiasValue" && raw is SignedRational bias && bias.Denominator != 0)
            {
                double ev = bias.ToDouble();
                return $"{(ev >= 0 ? "+" : string.Empty)}{ev.ToString("0.##", CultureInfo.InvariantCulture)} EV";
            }

            if (tagName == "Orientation" && raw is ushort orient)
            {
                return orient switch
                {
                    1 => "Horizontal (Normal)",
                    2 => "Mirror Horizontal",
                    3 => "Rotate 180°",
                    4 => "Mirror Vertical",
                    5 => "Mirror Horizontal + Rotate 270°",
                    6 => "Rotate 90° CW",
                    7 => "Mirror Horizontal + Rotate 90°",
                    8 => "Rotate 270° CW",
                    _ => orient.ToString()
                };
            }

            if (tagName == "ColorSpace" && raw is ushort cs)
            {
                return cs switch
                {
                    1 => "sRGB",
                    2 => "Adobe RGB",
                    65535 => "Uncalibrated",
                    _ => cs.ToString()
                };
            }

            if (tagName == "ResolutionUnit" && raw is ushort resUnit)
            {
                return resUnit switch
                {
                    2 => "Inches (DPI)",
                    3 => "Centimetres (DPCM)",
                    _ => resUnit.ToString()
                };
            }

            if (tagName == "WhiteBalance" && raw is ushort wb)
                return wb == 0 ? "Auto" : (wb == 1 ? "Manual" : wb.ToString());

            if (tagName == "ExposureMode" && raw is ushort expMode)
            {
                return expMode switch
                {
                    0 => "Auto",
                    1 => "Manual",
                    2 => "Auto Bracket",
                    _ => expMode.ToString()
                };
            }

            if (tagName == "ExposureProgram" && raw is ushort prog)
            {
                return prog switch
                {
                    0 => "Not Defined",
                    1 => "Manual",
                    2 => "Program AE",
                    3 => "Aperture Priority",
                    4 => "Shutter Priority",
                    5 => "Creative (Slow Speed)",
                    6 => "Action (High Speed)",
                    7 => "Portrait",
                    8 => "Landscape",
                    _ => prog.ToString()
                };
            }

            if (tagName == "MeteringMode" && raw is ushort meter)
            {
                return meter switch
                {
                    0 => "Unknown",
                    1 => "Average",
                    2 => "Center-Weighted Average",
                    3 => "Spot",
                    4 => "Multi-Spot",
                    5 => "Multi-Segment (Pattern)",
                    6 => "Partial",
                    255 => "Other",
                    _ => meter.ToString()
                };
            }

            if (tagName == "Flash" && raw is ushort flash)
            {
                bool fired = (flash & 0x1) != 0;
                return fired ? $"Flash Fired (0x{flash:X2})" : $"No Flash (0x{flash:X2})";
            }

            if (tagName is "DateTimeOriginal" or "DateTimeDigitized" or "DateTime" && raw is string dateStr)
                return FormatExifDate(dateStr) ?? dateStr;

            return raw switch
            {
                Rational r => r.Denominator != 0
                    ? $"{r.ToDouble().ToString("0.###", CultureInfo.InvariantCulture)} ({r.Numerator}/{r.Denominator})"
                    : $"{r.Numerator}/{r.Denominator}",
                SignedRational sr => sr.Denominator != 0
                    ? $"{sr.ToDouble().ToString("0.###", CultureInfo.InvariantCulture)} ({sr.Numerator}/{sr.Denominator})"
                    : $"{sr.Numerator}/{sr.Denominator}",
                ushort[] shorts => string.Join(", ", shorts),
                uint[] uints => string.Join(", ", uints),
                byte[] bytes => BitConverter.ToString(bytes.Take(24).ToArray()) +
                                (bytes.Length > 24 ? $" ... ({bytes.Length} bytes)" : string.Empty),
                int[] ints => string.Join(", ", ints),
                short[] sshorts => string.Join(", ", sshorts),
                long[] longs => string.Join(", ", longs),
                double[] doubles => string.Join(", ", doubles.Select(d => d.ToString("0.###", CultureInfo.InvariantCulture))),
                float[] floats => string.Join(", ", floats.Select(f => f.ToString("0.###", CultureInfo.InvariantCulture))),
                Rational[] rationals => string.Join(", ", rationals.Select(r => $"{r.Numerator}/{r.Denominator}")),
                SignedRational[] signedRationals => string.Join(", ", signedRationals.Select(r => $"{r.Numerator}/{r.Denominator}")),
                _ => value.ToString()?.Trim() ?? string.Empty
            };
        }
    }
}

