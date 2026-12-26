using System.Text.Json;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor
{
    // Saves and loads devices using a JSON file
    public static class JsonStorage
    {
        // JSON settings: easy to read, and status saved as text (Online, Offline)
        private static readonly JsonSerializerOptions options =
            new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };

        // Save the device list to a JSON file
        public static void SaveDevices(List<Device> devices, string path)
        {
            try
            {
                string json = JsonSerializer.Serialize(devices, options);

                // Write to a temp file first, then replace the real file.
                // This way the old data is safe if something goes wrong while writing.
                string tempPath = path + ".tmp";
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, path, true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Logger.Instance.WriteLog($"Error saving file: {ex.Message}");
                throw new DataStorageException(
                    $"Could not save devices to '{path}': {ex.Message}");
            }
        }

        // Load the device list from a JSON file
        public static List<Device> LoadDevices(string path)
        {
            // File does not exist yet (normal on the first run)
            if (!File.Exists(path))
            {
                Logger.Instance.WriteLog($"File '{path}' not found. Starting with empty list.");
                return new List<Device>();
            }

            string json;

            try
            {
                json = File.ReadAllText(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Logger.Instance.WriteLog($"Error reading file: {ex.Message}");
                throw new DataStorageException(
                    $"Could not read '{path}': {ex.Message}");
            }

            // File exists but is empty
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Device>();
            }

            try
            {
                List<Device>? devices =
                    JsonSerializer.Deserialize<List<Device>>(json, options);

                if (devices == null || devices.Contains(null!))
                {
                    throw new DataStorageException(
                        $"'{path}' does not contain a valid device list.");
                }

                return devices;
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidDeviceDataException)
            {
                // Bad JSON text, or a device with wrong data (for example a bad IP).
                // Keep a copy of the broken file so the data is not lost.
                string backupPath = path + ".corrupt";

                try
                {
                    File.Copy(path, backupPath, true);
                }
                catch (IOException)
                {
                    // Backup failed, but we still report the main problem below
                }

                Logger.Instance.WriteLog($"Bad data in '{path}': {ex.Message}");
                throw new DataStorageException(
                    $"'{path}' has bad data ({ex.Message}). A backup copy was saved as '{backupPath}'.");
            }
        }
    }
}