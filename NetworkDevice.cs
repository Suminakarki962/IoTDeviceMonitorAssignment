namespace IoTDeviceMonitor
{
    /// <summary>
    /// Child class that inherits Device.
    /// Demonstrates inheritance and interface implementation.
    /// </summary>
    public class NetworkDevice : Device, IDisplayable
    {
        // Parameter order now matches the Device constructor (id, name, ip, status)
        // so the two values can no longer be swapped by mistake.
        public NetworkDevice(
            int id,
            string name,
            string ipAddress,
            DeviceStatus status)
            : base(id, name, ipAddress, status)
        {
        }

        public void DisplayInfo()
        {
            Console.WriteLine(
                $"ID: {DeviceId} | " +
                $"Name: {DeviceName} | " +
                $"IP: {IpAddress} | " +
                $"Status: {Status}");
        }
    }
}