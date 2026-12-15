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
