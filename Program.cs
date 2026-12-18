using IoTDeviceMonitor;

DeviceManager manager =
    new DeviceManager();

Device d1 =
    new Device(
        1,
        "Router01",
        "192.168.1.1",
        "Online");

manager.AddDevice(d1);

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