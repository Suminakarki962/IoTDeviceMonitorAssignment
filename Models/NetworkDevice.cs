namespace IoTDeviceMonitor
{
    // Child class that inherits Device
    public class NetworkDevice : Device, IDisplayable
    {
        public NetworkDevice(
            int id,
            string name,
            string ipAddress,
            DeviceStatus status)
            : base(id, name, ipAddress, status)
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