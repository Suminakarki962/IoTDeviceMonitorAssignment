using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    // Stores device information
    public class Device
    {
        // Private setters: values are validated once in the constructor
        // and cannot be changed to something invalid later (encapsulation).
        public int DeviceId { get; private set; }

        public string DeviceName { get; private set; }

        public string IpAddress { get; private set; }

        public DeviceStatus Status { get; private set; }

        // Constructor - validates every value before the object is created
        public Device(int id,
                      string name,
                      string ip,
                      DeviceStatus status)
        {
            DeviceId = Validator.ValidateId(id);
            DeviceName = Validator.ValidateName(name);
            IpAddress = Validator.ValidateIp(ip);
            Status = status;
        }

        // The only way to change the status from outside the class
        public void ChangeStatus(DeviceStatus newStatus)
        {
            Status = newStatus;
        }

        // Display device information in readable format
        public override string ToString()
        {
            return $"ID: {DeviceId} | Name: {DeviceName} | IP: {IpAddress} | Status: {Status}";
        }
    }
}