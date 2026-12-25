using System.Text.Json.Serialization;

namespace IoTDeviceMonitor
{
    // Child class that inherits Device
    public class NetworkDevice : Device, IDisplayable
    {
        // [JsonConstructor] + parameter names matching the properties
        // let the JSON loader create this class
        [JsonConstructor]
        public NetworkDevice(
            int deviceId,
            string deviceName,
            string ipAddress,
            DeviceStatus status)
            : base(deviceId, deviceName, ipAddress, status)
        {
        }

        // Override: this device type is "Network"
        public override string GetDeviceType()
        {
            return "Network";
        }

        public void DisplayInfo()
        {
            Console.WriteLine(ToString());
        }
    }
}