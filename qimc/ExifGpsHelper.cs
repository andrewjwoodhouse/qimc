using ImageMagick;
using System.Diagnostics;
using System.Globalization;

namespace qimc
{
    public sealed record GpsLocation(double Latitude, double Longitude, double? AltitudeMeters)
    {
        public string DecimalPair =>
            $"{Latitude.ToString("F6", CultureInfo.InvariantCulture)}, {Longitude.ToString("F6", CultureInfo.InvariantCulture)}";

        public string GoogleMapsUrl =>
            $"https://www.google.com/maps/search/?api=1&query={Latitude.ToString("F6", CultureInfo.InvariantCulture)},{Longitude.ToString("F6", CultureInfo.InvariantCulture)}";

        public string FormattedCoordinates
        {
            get
            {
                string latDir = Latitude >= 0 ? "N" : "S";
                string lonDir = Longitude >= 0 ? "E" : "W";
                string coords = $"{Math.Abs(Latitude).ToString("F6", CultureInfo.InvariantCulture)}° {latDir}, {Math.Abs(Longitude).ToString("F6", CultureInfo.InvariantCulture)}° {lonDir}";
                if (AltitudeMeters.HasValue)
                {
                    coords += $"  •  Alt: {AltitudeMeters.Value.ToString("F1", CultureInfo.InvariantCulture)} m";
                }
                return coords;
            }
        }

        public string CompactCoordinates
        {
            get
            {
                string latDir = Latitude >= 0 ? "N" : "S";
                string lonDir = Longitude >= 0 ? "E" : "W";
                return $"{Math.Abs(Latitude).ToString("F4", CultureInfo.InvariantCulture)}° {latDir}, {Math.Abs(Longitude).ToString("F4", CultureInfo.InvariantCulture)}° {lonDir}";
            }
        }
    }

    public static class ExifGpsHelper
    {
        public static bool TryExtractGps(MagickImage image, out GpsLocation location)
        {
            location = null;
            if (image == null)
                return false;

            return TryExtractGps(image.GetExifProfile(), out location);
        }

        public static bool TryExtractGps(IExifProfile exifProfile, out GpsLocation location)
        {
            location = null;
            if (exifProfile == null)
                return false;

            var latValue = exifProfile.GetValue(ExifTag.GPSLatitude)?.Value;
            var lonValue = exifProfile.GetValue(ExifTag.GPSLongitude)?.Value;
            if (latValue == null || lonValue == null || latValue.Length < 3 || lonValue.Length < 3)
                return false;

            if (!TryConvertDmsToDecimal(latValue, out double lat) ||
                !TryConvertDmsToDecimal(lonValue, out double lon))
            {
                return false;
            }

            string latRef = exifProfile.GetValue(ExifTag.GPSLatitudeRef)?.Value?.Trim();
            string lonRef = exifProfile.GetValue(ExifTag.GPSLongitudeRef)?.Value?.Trim();

            if (!string.IsNullOrEmpty(latRef) && latRef.StartsWith("S", StringComparison.OrdinalIgnoreCase))
                lat = -Math.Abs(lat);
            if (!string.IsNullOrEmpty(lonRef) && lonRef.StartsWith("W", StringComparison.OrdinalIgnoreCase))
                lon = -Math.Abs(lon);

            if (lat < -90.0 || lat > 90.0 || lon < -180.0 || lon > 180.0)
                return false;

            double? altitude = null;
            var altVal = exifProfile.GetValue(ExifTag.GPSAltitude);
            if (altVal != null && altVal.Value.Denominator != 0)
            {
                double altMeters = altVal.Value.ToDouble();
                if (!double.IsNaN(altMeters) && !double.IsInfinity(altMeters))
                {
                    var altRef = exifProfile.GetValue(ExifTag.GPSAltitudeRef);
                    if (altRef != null && altRef.Value == 1)
                    {
                        altMeters = -Math.Abs(altMeters);
                    }
                    altitude = altMeters;
                }
            }

            location = new GpsLocation(lat, lon, altitude);
            return true;
        }

        private static bool TryConvertDmsToDecimal(Rational[] dms, out double decimalDegrees)
        {
            decimalDegrees = 0;
            if (dms == null || dms.Length < 3)
                return false;

            if (dms[0].Denominator == 0 || dms[1].Denominator == 0 || dms[2].Denominator == 0)
                return false;

            double degrees = dms[0].ToDouble();
            double minutes = dms[1].ToDouble();
            double seconds = dms[2].ToDouble();

            if (double.IsNaN(degrees) || double.IsNaN(minutes) || double.IsNaN(seconds) ||
                double.IsInfinity(degrees) || double.IsInfinity(minutes) || double.IsInfinity(seconds))
            {
                return false;
            }

            decimalDegrees = degrees + (minutes / 60.0) + (seconds / 3600.0);
            return true;
        }

        public static void OpenInGoogleMaps(GpsLocation location, IWin32Window owner = null)
        {
            if (location == null)
                return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = location.GoogleMapsUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Unable to open Google Maps:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

