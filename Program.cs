using IoTDeviceMonitor;

DeviceManager manager =
    new DeviceManager();

Device d1 =
    new Device(
        1,
        "Router01",
        "192.168.1.1",
        DeviceStatus.Online);

manager.AddDevice(d1);
// Add more devices to test the sorting algorithm
manager.AddDevice(new Device(
    2, "Switch01", "192.168.1.2", DeviceStatus.Online));

manager.AddDevice(new Device(
    3, "AccessPoint01", "192.168.1.3", DeviceStatus.Offline));

// Test validation: an invalid IP must be rejected with a clear message
try
{
    manager.AddDevice(new Device(
        4, "BadDevice", "192.168.1", DeviceStatus.Online));
}
catch (InvalidDeviceDataException ex)
{
    Console.WriteLine($"Rejected: {ex.Message}");
}

// Sort all devices alphabetically by name
manager.SortDevices();

// Display the sorted device list
Console.WriteLine("Devices sorted by name:");
manager.ViewDevices();
// Search for a device using its ID
Console.WriteLine("\nSearching for Device ID 1...");

// Call the linear search method
Device? foundDevice = manager.SearchDevice(1);

// Display the search result
if (foundDevice != null)
{
    Console.WriteLine("Device Found:");
    Console.WriteLine(foundDevice);
}
else
{
    Console.WriteLine("Device Not Found.");
}