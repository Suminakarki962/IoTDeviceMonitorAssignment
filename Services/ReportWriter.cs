using System.Text;

namespace IoTDeviceMonitor
{
    // Writes a CSV report of all devices
    public static class ReportWriter
    {
        public static void ExportToCsv(List<Device> devices, string path)
        {
            try
            {
                StringBuilder csv = new StringBuilder();

                // Header row
                csv.AppendLine("Type,ID,Name,IP Address,Status,Details");

                // One row for each device
                foreach (Device device in devices)
                {
                    csv.AppendLine(
                        Escape(device.GetDeviceType()) + "," +
                        device.DeviceId + "," +
                        Escape(device.DeviceName) + "," +
                        Escape(device.IpAddress) + "," +
                        device.Status + "," +
                        Escape(device.GetExtraInfo()));
                }

                File.WriteAllText(path, csv.ToString());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Logger.Instance.WriteLog($"Error writing report: {ex.Message}");
                throw new DataStorageException(
                    $"Could not write the report to '{path}': {ex.Message}");
            }
        }

        // Put quotes around text that has a comma or a quote, so the CSV stays correct
        private static string Escape(string text)
        {
            if (text.Contains(',') || text.Contains('"') || text.Contains('\n'))
            {
                return "\"" + text.Replace("\"", "\"\"") + "\"";
            }

            return text;
        }
    }
}