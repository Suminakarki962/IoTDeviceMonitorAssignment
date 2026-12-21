using IoTDeviceMonitor;

// ---------- Test 1: save devices to a JSON file ----------
DeviceManager manager =
    new DeviceManager();

manager.AddDevice(new Device(
    1, "Router01", "192.168.1.1", DeviceStatus.Online));

manager.AddDevice(new Device(
    2, "Switch01", "192.168.1.2", DeviceStatus.Maintenance));

manager.AddDevice(new Device(
    3, "AccessPoint01", "192.168.1.3", DeviceStatus.Offline));

manager.SaveDevices("devices.json");
Console.WriteLine("Saved 3 devices to devices.json");

// ---------- Test 2: load devices into a new manager ----------
Console.WriteLine("\nLoading devices from devices.json...");

DeviceManager loadedManager =
    new DeviceManager();

loadedManager.LoadDevices("devices.json");
loadedManager.ViewDevices();

// ---------- Test 3: file does not exist ----------
Console.WriteLine("\nLoading from a missing file...");

DeviceManager emptyManager =
    new DeviceManager();

emptyManager.LoadDevices("missing_file.json");
Console.WriteLine("No error. Started with an empty list.");

// ---------- Test 4: file has broken JSON ----------
Console.WriteLine("\nLoading from a broken file...");

File.WriteAllText("broken.json", "{ this is not valid json");

try
{
    DeviceManager brokenManager =
        new DeviceManager();

    brokenManager.LoadDevices("broken.json");
}
catch (DataStorageException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

// ---------- Test 5: valid JSON but wrong device data (bad IP) ----------
Console.WriteLine("\nLoading a file with a wrong IP address...");

File.WriteAllText("bad_ip.json",
    "[{ \"DeviceId\": 1, \"DeviceName\": \"Router01\", " +
    "\"IpAddress\": \"999.1.1.1\", \"Status\": \"Online\" }]");

try
{
    DeviceManager badIpManager =
        new DeviceManager();

    badIpManager.LoadDevices("bad_ip.json");
}
catch (DataStorageException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}