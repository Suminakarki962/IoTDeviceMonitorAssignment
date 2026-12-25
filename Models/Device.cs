using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor

{
    // Stores device information
    // These attributes tell the JSON loader which child class to create
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NetworkDevice), "network")]
    [JsonDerivedType(typeof(Sensor), "sensor")]
    [JsonDerivedType(typeof(Camera), "camera")]
    public class Device
    {
        // Values can only be set inside this class
        public int DeviceId { get; private set; }

        public string DeviceName { get; private set; }

        public string IpAddress { get; private set; }

        public DeviceStatus Status { get; private set; }

        // Constructor - checks the data before creating the device
        // [JsonConstructor] lets the JSON loader use this constructor,
        // so loaded data is also checked. Parameter names match the property names.
        [JsonConstructor]
        public Device(int deviceId,
                      string deviceName,
                      string ipAddress,
                      DeviceStatus status)
        {
            DeviceId = Validator.ValidateId(deviceId);
            DeviceName = Validator.ValidateName(deviceName);
            IpAddress = Validator.ValidateIp(ipAddress);
            Status = status;
        }

        // Change the status of the device
        public void ChangeStatus(DeviceStatus newStatus)
        {
            Status = newStatus;
        }

        // Child classes can change this to show their own type name
        public virtual string GetDeviceType()
        {
            return "Device";
        }

        // Child classes can change this to add their own extra details
        public virtual string GetExtraInfo()
        {
            return "";
        }

        // Show device information in readable format
        public override string ToString()
        {
            string text =
                $"[{GetDeviceType()}] ID: {DeviceId} | Name: {DeviceName} | IP: {IpAddress} | Status: {Status}";

            string extra = GetExtraInfo();

            if (extra != "")
            {
                text += " | " + extra;
            }

            return text;
        }
    }
}