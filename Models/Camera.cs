using System.Text.Json.Serialization;

namespace IoTDeviceMonitor
{
    // Camera is a device that has a resolution
    public class Camera : Device, IDisplayable
    {
        public string Resolution { get; private set; }

        [JsonConstructor]
        public Camera(
            int deviceId,
            string deviceName,
            string ipAddress,
            DeviceStatus status,
            string resolution)
            : base(deviceId, deviceName, ipAddress, status)
        {
            Resolution = Validator.ValidateText(resolution, "Resolution");
        }

        // Override: this device type is "Camera"
        public override string GetDeviceType()
        {
            return "Camera";
        }

        // Override: add camera details to the output
        public override string GetExtraInfo()
        {
            return $"Resolution: {Resolution}";
        }

        public void DisplayInfo()
        {
            Console.WriteLine(ToString());
        }
    }
}