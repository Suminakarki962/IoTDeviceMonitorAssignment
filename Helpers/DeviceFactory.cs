namespace IoTDeviceMonitor
{
    // Factory pattern: one place that decides which device class to create
    public static class DeviceFactory
    {
        // detail = sensor type (for Sensor) or resolution (for Camera)
        // reading = sensor reading (only used for Sensor)
        public static Device CreateDevice(
            DeviceType type,
            int id,
            string name,
            string ip,
            DeviceStatus status,
            string detail = "",
            double reading = 0)
        {
            switch (type)
            {
                case DeviceType.Network:
                    return new NetworkDevice(id, name, ip, status);
                case DeviceType.Sensor:
                    return new Sensor(id, name, ip, status, detail, reading);
                case DeviceType.Camera:
                    return new Camera(id, name, ip, status, detail);
                default:
                    throw new InvalidDeviceDataException("Unknown device type.");
            }
        }
    }
}