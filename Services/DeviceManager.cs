using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    public class DeviceManager
    {
        private List<Device> devices =
            new List<Device>();

        // Read-only view of all devices (used by unit tests)
        public IReadOnlyList<Device> Devices
        {
            get { return devices; }
        }

        // Number of devices currently stored
        public int DeviceCount
        {
            get { return devices.Count; }
        }
        // Add device into collection
        public void AddDevice(Device device)
        {
            // Check every existing device for duplicate ID, name or IP
            foreach (Device existing in devices)
            {
                if (existing.DeviceId == device.DeviceId)
                {
                    throw new DuplicateDeviceException(
                        $"A device with ID {device.DeviceId} already exists.");
                }

                if (string.Equals(existing.DeviceName, device.DeviceName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new DuplicateDeviceException(
                        $"A device with name '{device.DeviceName}' already exists.");
                }

                if (existing.IpAddress == device.IpAddress)
                {
                    throw new DuplicateDeviceException(
                        $"A device with IP address {device.IpAddress} already exists.");
                }
            }

            devices.Add(device);

            Logger.Instance.WriteLog(
                $"Added: {device.DeviceName}");
        }

        // Change the status of a device using its ID
        public void UpdateStatus(int deviceId, DeviceStatus newStatus)
        {
            Device? device = SearchDevice(deviceId);

            // Stop if the device does not exist
            if (device == null)
            {
                throw new DeviceNotFoundException(
                    $"No device found with ID {deviceId}.");
            }

            DeviceStatus oldStatus = device.Status;

            device.ChangeStatus(newStatus);

            // Record the change in the log file
            Logger.Instance.WriteLog(
                $"Status changed: {device.DeviceName} {oldStatus} -> {newStatus}");
        }

        // Save all devices to a JSON file
        public void SaveDevices(string path = "devices.json")
        {
            JsonStorage.SaveDevices(devices, path);

            Logger.Instance.WriteLog($"Saved {devices.Count} devices to {path}");
        }

        // Load devices from a JSON file and add them to the list
        public void LoadDevices(string path = "devices.json")
        {
            List<Device> loaded = JsonStorage.LoadDevices(path);
            int count = 0;

            foreach (Device device in loaded)
            {
                try
                {
                    // AddDevice also checks for duplicates
                    AddDevice(device);
                    count++;
                }
                catch (DuplicateDeviceException ex)
                {
                    Logger.Instance.WriteLog($"Skipped duplicate while loading: {ex.Message}");
                }
            }

            Logger.Instance.WriteLog($"Loaded {count} devices from {path}");
        }
        // Write a CSV report of all devices
        public void ExportReport(string path = "report.csv")
        {
            ReportWriter.ExportToCsv(devices, path);

            Logger.Instance.WriteLog($"Exported report with {devices.Count} devices to {path}");
        }

        // Display all devices
        public void ViewDevices()
        {
            if (devices.Count == 0)
            {
                Console.WriteLine("No devices to show.");
                return;
            }

            foreach (var device in devices)
            {
                Console.WriteLine(device);
            }
        }
        // Linear search algorithm to find a device by its ID
        public Device? SearchDevice(int deviceId)
        {
            // Check each device in the list
            foreach (Device device in devices)
            {
                // Check whether the device ID matches
                if (device.DeviceId == deviceId)
                {
                    return device;
                }
            }

            // Return null if the device is not found
            return null;
        }
        // Bubble Sort algorithm to sort devices by name
        public void SortDevices()
        {
            // Compare devices one by one
            for (int i = 0; i < devices.Count - 1; i++)
            {
                for (int j = 0; j < devices.Count - i - 1; j++)
                {
                    // Check if device names are in the wrong order
                    if (string.Compare(
                        devices[j].DeviceName,
                        devices[j + 1].DeviceName,
                        StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Swap the two devices
                        Device temp = devices[j];
                        devices[j] = devices[j + 1];
                        devices[j + 1] = temp;
                    }
                }
            }

            // Record sorting activity in the log file
            Logger.Instance.WriteLog("Devices sorted by name");
        }
    }
}