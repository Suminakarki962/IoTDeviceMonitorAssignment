using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    // Stores device information
    public class Device
    {
        public int DeviceId { get; set; }

        public string DeviceName { get; set; }

        public string IpAddress { get; set; }

        public string Status { get; set; }

        // Constructor
        public Device(int id,
                      string name,
                      string ip,
                      string status)
        {
            DeviceId = id;
            DeviceName = name;
            IpAddress = ip;
            Status = status;
        }

        // Display device information in readable format
        public override string ToString()
        {
            return $"ID: {DeviceId} | Name: {DeviceName} | IP: {IpAddress} | Status: {Status}";
        }
    }
}