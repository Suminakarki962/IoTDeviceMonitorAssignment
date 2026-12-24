namespace IoTDeviceMonitor
{
    /// <summary>
    /// Allowed states of a device. Using an enum instead of a string means
    /// typos such as "Onlin" or "ONLINE" can no longer enter the system.
    /// </summary>
    public enum DeviceStatus
    {
        Online,
        Offline,
        Maintenance
    }
}