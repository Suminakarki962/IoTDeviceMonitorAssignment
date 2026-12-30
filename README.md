# IoT Device Monitoring System

A C# console application for managing IoT devices (network devices, sensors and cameras).
It was made for the **CET2007** module, Scenario 2: IoT Device Monitoring System.

## Features

- Add devices: Network device, Sensor or Camera
- Update the status of a device (Online, Offline, Maintenance)
- View all devices
- Search a device by ID
- Sort devices by name
- Save devices to a JSON file and load them again
- Export a report to a CSV file (can be opened in Excel)
- Input checking (ID, name, IP address, sensor type, resolution)
- Duplicate check (ID, name and IP address must be unique)
- Error messages and a log file (`logs.txt`)

## Technologies

- C# and .NET 10 (console application)
- Visual Studio 2022
- System.Text.Json (JSON save/load)
- xUnit (unit tests)
- Git and GitHub, Trello (planning)

## How to run

1. Install Visual Studio with the **.NET desktop development** workload (.NET 10 SDK).
2. Clone the project: `git clone https://github.com/Suminakarki962/IoTDeviceMonitorAssignment.git`
3. Open `IoTDeviceMonitor.slnx` in Visual Studio.
4. Press **Ctrl + F5** to run the program.

## How to use

When the program starts, the main menu is shown:

```
===== IoT Device Monitor =====
1. Add device
2. Update device status
3. View all devices
4. Search device by ID
5. Sort devices by name
6. Save devices to file
7. Load devices from file
8. Export report (CSV)
0. Exit
```

Type the number of the option and press Enter. Devices are not loaded automatically
when the program starts. Use option 7 to load them from `devices.json`, then option 3 to view them.

Files created by the program (in the program's folder):

| File | Purpose |
|---|---|
| `devices.json` | Saved devices (option 6) |
| `report.csv` | CSV report (option 8) |
| `logs.txt` | Log of actions and errors |

## Project structure

```
IoTDeviceMonitor
├── Models          Device, NetworkDevice, Sensor, Camera, DeviceStatus, DeviceType
├── Interfaces      IDisplayable
├── Exceptions      InvalidDeviceDataException, DuplicateDeviceException,
│                   DeviceNotFoundException, DataStorageException
├── Helpers         Validator, DeviceFactory
├── Services        DeviceManager, JsonStorage, ReportWriter, Logger
├── UI              Menu
└── Program.cs      Starts the program
```

The unit tests are in a separate project: `IoTDeviceMonitor.Tests`.

## Object-oriented design

- **Encapsulation:** device properties use `private set`. Values are checked in the constructor.
- **Inheritance:** `NetworkDevice`, `Sensor` and `Camera` inherit from `Device`.
- **Polymorphism:** `GetDeviceType()` and `GetExtraInfo()` are `virtual` in `Device` and
  overridden in the child classes. `ToString()` uses them to show the right information.
- **Interface:** `IDisplayable` is implemented by all three child classes.
- **Custom exceptions:** four exception classes give clear error messages.

## Design patterns

- **Singleton:** `Logger.Instance` gives the one and only logger for the whole program, so all
  messages go to the same `logs.txt` file.
- **Factory:** `DeviceFactory.CreateDevice(...)` decides which device class to create
  (`NetworkDevice`, `Sensor` or `Camera`), so the menu code does not need to know the details.

## Data and algorithms

- Devices are stored in a `List<Device>` inside `DeviceManager`.
- **Search:** linear search by device ID.
- **Sort:** bubble sort by device name.
- **JSON:** the list is saved with polymorphic serialization (a `type` field), so Sensor and
  Camera are loaded back as the correct class. The file is written to a temporary file first,
  so old data is safe if saving fails. A broken file is copied to `.corrupt` before an error is shown.
- **CSV:** `ReportWriter` writes one row per device. Text with a comma is put in quotes.

## Testing

Unit tests are written with xUnit. To run them in Visual Studio:
**Test → Test Explorer → Run All Tests**.

The tests check:

- Device creation and ID checking
- Validator (IP address and name rules)
- DeviceManager (add, duplicate error, search, update status, sort)

## Planning and version control

- Work was planned on a Trello board (lists: To Do, In Progress, Testing, Done).
- Code was committed to GitHub regularly in small steps (see the commit history).

## Author

Name: Sumina Karki
Student ID: 250784114
Module: CET2007 - Scenario 2: IoT Device Monitoring System