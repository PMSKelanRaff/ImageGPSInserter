using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing; // Required for Image class
using System.IO;
using System.Linq;

namespace ImageGPSInserter.Classes
{
    public class GpsData
    {
        // Instance Properties 
        public string ImageIntervalKey { get; set; }
        public double Latitude { get; set; }
        public char LatIndicator { get; set; }
        public double Longitude { get; set; }
        public char LonIndicator { get; set; }

        public double DecimalLatitude
        {
            get
            {
                double degrees = Math.Floor(Latitude / 100);
                double minutes = Latitude - (degrees * 100);
                double decimalDegrees = degrees + (minutes / 60);
                return (LatIndicator == 'S') ? -decimalDegrees : decimalDegrees;
            }
        }

        public double DecimalLongitude
        {
            get
            {
                double degrees = Math.Floor(Longitude / 100);
                double minutes = Longitude - (degrees * 100);
                double decimalDegrees = degrees + (minutes / 60);
                return (LonIndicator == 'W') ? -decimalDegrees : decimalDegrees;
            }
        }


        // STATIC Helper Methods
        private static ExifRational[] ConvertDecimalToExifRational(double decimalDegrees)
        {
            decimalDegrees = Math.Abs(decimalDegrees);
            double degrees = Math.Floor(decimalDegrees);
            double minutesAndSeconds = (decimalDegrees - degrees) * 60;
            double minutes = Math.Floor(minutesAndSeconds);
            double seconds = (minutesAndSeconds - minutes) * 60;

            const long DENOMINATOR = 10000;

            return new ExifRational[] {
                new ExifRational { Numerator = (long)degrees, Denominator = 1 },
                new ExifRational { Numerator = (long)minutes, Denominator = 1 },
                new ExifRational { Numerator = (long)(seconds * DENOMINATOR), Denominator = DENOMINATOR }
            };
        }

        private static void SetPropertyItem(Image image, int tagId, byte[] data, PropertyTagType type)
        {
            // Note: This requires the image to have at least one existing property item to clone
            if (image.PropertyItems.Length == 0) return;

            PropertyItem propItem = image.PropertyItems[0];
            propItem.Id = tagId;
            propItem.Type = (short)type;
            propItem.Len = data.Length;
            propItem.Value = data;
            image.SetPropertyItem(propItem);
        }

        private static void SetRationalPropertyItem(Image image, int tagId, ExifRational[] rationals)
        {
            if (image.PropertyItems.Length == 0) return;

            PropertyItem propItem = image.PropertyItems[0];
            propItem.Id = tagId;
            propItem.Type = (short)PropertyTagType.Rational;
            propItem.Len = rationals.Length * 8;

            byte[] data = new byte[propItem.Len];
            for (int i = 0; i < rationals.Length; i++)
            {
                Buffer.BlockCopy(BitConverter.GetBytes((int)rationals[i].Numerator), 0, data, i * 8, 4);
                Buffer.BlockCopy(BitConverter.GetBytes((int)rationals[i].Denominator), 0, data, i * 8 + 4, 4);
            }

            propItem.Value = data;
            image.SetPropertyItem(propItem);
        }


        // STATIC Main Process Method
        public static void ProcessImages(string imageFolderPath, Dictionary<string, GpsData> gpsLookup)
        {
            const int GPS_VERSION_ID = 0x0000;
            const int GPS_LATITUDE_REF = 0x0001;
            const int GPS_LATITUDE = 0x0002;
            const int GPS_LONGITUDE_REF = 0x0003;
            const int GPS_LONGITUDE = 0x0004;

            string[] imageFiles = Directory.GetFiles(imageFolderPath, "*.jpg", SearchOption.TopDirectoryOnly);

            foreach (string imagePath in imageFiles)
            {
                string filename = Path.GetFileNameWithoutExtension(imagePath);
                string[] parts = filename.Split(' ');

                if (parts.Length < 2) continue;
                string intervalKey = parts[1];

                if (gpsLookup.TryGetValue(intervalKey, out GpsData gpsData))
                {
                    string tempPath = Path.Combine(imageFolderPath, Guid.NewGuid().ToString() + ".tmp");

                    try
                    {
                        using (Image image = Image.FromFile(imagePath))
                        {
                            // Ensure image has property items (some stripped images might crash here)
                            if (image.PropertyItems.Length == 0) continue;

                            ExifRational[] latRationals = ConvertDecimalToExifRational(gpsData.DecimalLatitude);
                            ExifRational[] lonRationals = ConvertDecimalToExifRational(gpsData.DecimalLongitude);

                            SetPropertyItem(image, GPS_VERSION_ID, new byte[] { 2, 3, 0, 0 }, PropertyTagType.ByteArray);
                            SetPropertyItem(image, GPS_LATITUDE_REF, new byte[] { (byte)gpsData.LatIndicator, 0 }, PropertyTagType.ASCII);
                            SetRationalPropertyItem(image, GPS_LATITUDE, latRationals);
                            SetPropertyItem(image, GPS_LONGITUDE_REF, new byte[] { (byte)gpsData.LonIndicator, 0 }, PropertyTagType.ASCII);
                            SetRationalPropertyItem(image, GPS_LONGITUDE, lonRationals);

                            image.Save(tempPath, image.RawFormat);
                        }

                        File.Delete(imagePath);
                        File.Move(tempPath, imagePath);
                    }
                    catch (Exception ex)
                    {
                        if (File.Exists(tempPath)) File.Delete(tempPath);
                        System.Diagnostics.Debug.WriteLine($"Error processing {filename}: {ex.Message}");
                    }
                }
            }
        }
    }


    // Helper Classes accessible by GpsData 
    public class ExifRational
    {
        public long Numerator { get; set; }
        public long Denominator { get; set; }
    }

    public enum PropertyTagType : short
    {
        ByteArray = 1,
        ASCII = 2,
        Rational = 5
    }
}