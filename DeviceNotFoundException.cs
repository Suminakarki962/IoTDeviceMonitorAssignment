namespace IoTDeviceMonitor
{
    // Thrown when a device with the given ID does not exist
    public class DeviceNotFoundException : Exception
    {
        public DeviceNotFoundException(string message)
            : base(message)
        {
        }
    }
}