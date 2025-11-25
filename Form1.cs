using System.Drawing.Imaging;
using ImageGPSInserter.Classes;

namespace ImageGPSInserter
{
    public partial class ImageGPSInserter : Form
    {
        public ImageGPSInserter()
        {
            InitializeComponent();
        }

        //Buttons
        private void BtnBrowseImg_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {


                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string folderPath = dialog.SelectedPath;
                    textBoxImg.Text = folderPath;
                }
            }
        }

        private void BtnBrowseGPS_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select GPS Data File";
                dialog.Filter = "GPS Files (*.gps;*.kml)|*.gps;*.kml|All Files (*.*)|*.*";


                //  Set the flag to restore the directory after selection
                dialog.RestoreDirectory = true;

                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string filePath = dialog.FileName;
                    textBoxGPS.Text = filePath;

                }
            }
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            string gpsFilePath = textBoxGPS.Text;
            string imageFolderPath = textBoxImg.Text;

            if (string.IsNullOrEmpty(gpsFilePath) || string.IsNullOrEmpty(imageFolderPath))
            {
                MessageBox.Show("Please select both a GPS file and an image folder.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Parse the GPS data
            var gpsLookup = ParseGpsFile(gpsFilePath);

            if (gpsLookup.Count == 0)
            {
                MessageBox.Show("No valid 5m interval GPS records found in the file.", "Parsing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Start the Image Processing
            GpsData.ProcessImages(imageFolderPath, gpsLookup);
            MessageBox.Show($"Successfully processed {gpsLookup.Count} images.", "Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        // GPS Parsing Method
        public Dictionary<string, GpsData> ParseGpsFile(string filePath)
        {
            var gpsPoints = new Dictionary<string, GpsData>();

            // Only process lines that contain the marker for the 5m interval (9999)
            var relevantLines = File.ReadLines(filePath)
                .Where(line => line.Contains("$GPGGA") && line.Contains("9999"))
                .ToList();

            int intervalCounter = 0;

            foreach (var line in relevantLines)
            {
                // NMEA fields are comma-separated
                string[] fields = line.Split(',');

                // Ensure it's a valid GPGGA line with at least 6 fields
                if (fields.Length < 6) continue;

                try
                {
                    // The 5m interval key for matching images (e.g., "0000000", "0000005")
                    string intervalKey = (intervalCounter * 5).ToString("D7"); // D7 ensures 7 digits padding

                    var data = new GpsData
                    {
                        // Field 3: Latitude
                        Latitude = double.Parse(fields[2]),
                        LatIndicator = fields[3][0], // Field 4: N/S

                        // Field 5: Longitude
                        Longitude = double.Parse(fields[4]),
                        LonIndicator = fields[5][0]  // Field 6: E/W
                    };

                    // Add the data to the dictionary
                    gpsPoints[intervalKey] = data;

                    intervalCounter++;
                }
                catch (FormatException ex)
                {
                    // Log or handle any lines that fail to parse
                    System.Diagnostics.Debug.WriteLine($"Error parsing GPS line: {line}. Error: {ex.Message}");
                }
            }

            return gpsPoints;
        }
    }
    
}
