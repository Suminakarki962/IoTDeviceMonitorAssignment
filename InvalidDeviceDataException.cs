namespace IoTDeviceMonitor
{
    /// <summary>
    /// Thrown when a device is given invalid data (bad ID, empty name, wrong IP format).
    /// A custom exception lets the menu catch exactly this problem and show a friendly message.
    /// </summary>
    public class InvalidDeviceDataException : Exception
    {
        public InvalidDeviceDataException(string message)
            : base(message)
        {
        }
    }
}