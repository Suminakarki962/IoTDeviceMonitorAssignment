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
    }
}