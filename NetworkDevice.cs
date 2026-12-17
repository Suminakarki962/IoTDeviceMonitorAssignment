
namespace IoTDeviceMonitor
{
    /// <summary>
    /// Child class that inherits Device.
    /// Demonstrates inheritance and interface implementation.
    /// </summary>
    public class NetworkDevice : Device, IDisplayable
    {
        public NetworkDevice(
            int id,
            string name,
            string status,
            string ipAddress)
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
