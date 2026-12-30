# IoT Device Monitoring System

This is a C# console application for the CET2007 assignment (Scenario 2).
It is used to manage IoT devices like network devices, sensors and cameras.

Student ID: 250784114

## What the program can do

- Add a device (Network device, Sensor or Camera)
- Change the status of a device (Online, Offline, Maintenance)
- Show all devices
- Search a device by its ID
- Sort the devices by name
- Save the devices to a JSON file and load them back
- Export a report as a CSV file
- Check the input and show error messages when the data is wrong

## How to run

1. Open `IoTDeviceMonitor.slnx` in Visual Studio (.NET 10).
2. Press Ctrl + F5.
3. Choose a number from the menu.

Option 7 loads the saved devices. After loading, use option 3 to see them.
The program also creates `devices.json`, `report.csv` and `logs.txt`.

## Folders in the project

- Models: Device, NetworkDevice, Sensor, Camera and the two enums
- Interfaces: IDisplayable
- Exceptions: the four custom exception classes
- Helpers: Validator and DeviceFactory
- Services: DeviceManager, JsonStorage, ReportWriter and Logger
- UI: Menu

## OOP and design patterns

- Encapsulation: the properties of Device use private set, and the constructor checks the values.
- Inheritance: NetworkDevice, Sensor and Camera inherit from Device.
- Polymorphism: GetDeviceType() and GetExtraInfo() are overridden in the child classes.
- Interface: all three child classes use IDisplayable.
- Singleton: the Logger class has only one object (Logger.Instance).
- Factory: DeviceFactory creates the correct device class.

## Testing

Unit tests are in the IoTDeviceMonitor.Tests project (xUnit).
To run them: Test > Test Explorer > Run All Tests.

## Planning

I used a Trello board to plan the work and made small GitHub commits regularly.