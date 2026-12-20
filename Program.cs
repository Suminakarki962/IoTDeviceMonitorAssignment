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
// Add more devices to test sorting
manager.AddDevice(new Device(
    2, "Switch01", "192.168.1.2", DeviceStatus.Online));

manager.AddDevice(new Device(
    3, "AccessPoint01", "192.168.1.3", DeviceStatus.Offline));

// Try to add a device with a wrong IP (should be rejected)
try
{
    manager.AddDevice(new Device(
        4, "BadDevice", "192.168.1", DeviceStatus.Online));
}
catch (InvalidDeviceDataException ex)
{
    Console.WriteLine($"Rejected: {ex.Message}");
}

// Try to add devices with duplicate data (all should be rejected)
Console.WriteLine("\nTesting duplicate prevention...");

try
{
    // Same ID as Router01
    manager.AddDevice(new Device(
        1, "Router02", "192.168.1.10", DeviceStatus.Online));
}
catch (DuplicateDeviceException ex)
{
    Console.WriteLine($"Rejected: {ex.Message}");
}

try
{
    // Same name as Switch01 (different case)
    manager.AddDevice(new Device(
        5, "switch01", "192.168.1.11", DeviceStatus.Online));
}
catch (DuplicateDeviceException ex)
{
    Console.WriteLine($"Rejected: {ex.Message}");
}

try
{
    // Same IP as AccessPoint01
    manager.AddDevice(new Device(
        6, "Camera01", "192.168.1.3", DeviceStatus.Online));
}
catch (DuplicateDeviceException ex)
{
    Console.WriteLine($"Rejected: {ex.Message}");
}

// Test status update
Console.WriteLine("\nUpdating status of Device ID 2 to Maintenance...");
manager.UpdateStatus(2, DeviceStatus.Maintenance);

// Try to update a device that does not exist
try
{
    manager.UpdateStatus(99, DeviceStatus.Offline);
}
catch (DeviceNotFoundException ex)
{
    Console.WriteLine($"Rejected: {ex.Message}");
}

// Sort devices by name
manager.SortDevices();

// Show the sorted devices
Console.WriteLine("\nDevices sorted by name:");
manager.ViewDevices();

// Search for a device using its ID
Console.WriteLine("\nSearching for Device ID 1...");

// Call the linear search method
Device? foundDevice = manager.SearchDevice(1);

// Show the search result
if (foundDevice != null)
{
    Console.WriteLine("Device Found:");
    Console.WriteLine(foundDevice);
}
else
{
    Console.WriteLine("Device Not Found.");
}