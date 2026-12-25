using System.Text.Json.Serialization;

namespace IoTDeviceMonitor
{
    // Sensor is a device that has a sensor type and a reading
    public class Sensor : Device, IDisplayable
    {
        public string SensorType { get; private set; }

        public double Reading { get; private set; }

        [JsonConstructor]
        public Sensor(
            int deviceId,
            string deviceName,
            string ipAddress,
            DeviceStatus status,
            string sensorType,
            double reading)
            : base(deviceId, deviceName, ipAddress, status)
        {
            SensorType = Validator.ValidateText(sensorType, "Sensor type");
            Reading = reading;
        }

        // Override: this device type is "Sensor"
        public override string GetDeviceType()
        {
            return "Sensor";
        }

        // Override: add sensor details to the output
        public override string GetExtraInfo()
        {
            return $"Sensor Type: {SensorType} | Reading: {Reading}";
        }

        public void DisplayInfo()
        {
            Console.WriteLine(ToString());
        }
    }
}