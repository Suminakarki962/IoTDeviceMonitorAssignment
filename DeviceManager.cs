using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    public class DeviceManager
    {
        private List<Device> devices =
            new List<Device>();

        // Add device into collection
        public void AddDevice(Device device)
        {
            devices.Add(device);

            Logger.WriteLog(
                $"Added: {device.DeviceName}");
        }

        // Display all devices
        public void ViewDevices()
        {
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
            Logger.WriteLog("Devices sorted by name");
        }
    }
}