namespace IoTDeviceMonitor
{
    // Thrown when a device ID, name or IP already exists
    public class DuplicateDeviceException : Exception
    {
        public DuplicateDeviceException(string message)
            : base(message)
        {
        }
    }
}