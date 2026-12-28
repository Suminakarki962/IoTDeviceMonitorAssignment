using System;
using System.Globalization;

namespace IoTDeviceMonitor
{
    public class Menu
    {
        private DeviceManager manager = new DeviceManager();

        // Show the menu again and again until the user chooses Exit
        public void Run()
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();

                // Stop if input is closed
                if (choice == null)
                {
                    break;
                }

                Console.WriteLine();

                switch (choice.Trim())
                {
                    case "1":
                        AddDevice();
                        break;
                    case "2":
                        UpdateStatus();
                        break;
                    case "3":
                        ViewDevices();
                        break;
                    case "4":
                        SearchDevice();
                        break;
                    case "5":
                        SortDevices();
                        break;
                    case "6":
                        SaveDevices();
                        break;
                    case "7":
                        LoadDevices();
                        break;
                    case "8":
                        ExportReport();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number from 0 to 8.");
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== IoT Device Monitor =====");
            Console.WriteLine("1. Add device");
            Console.WriteLine("2. Update device status");
            Console.WriteLine("3. View all devices");
            Console.WriteLine("4. Search device by ID");
            Console.WriteLine("5. Sort devices by name");
            Console.WriteLine("6. Save devices to file");
            Console.WriteLine("7. Load devices from file");
            Console.WriteLine("8. Export report (CSV)");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        private void AddDevice()
        {
            try
            {
                DeviceType type = ReadDeviceType();

                // Each value is checked as soon as it is entered
                int id = ReadId();

                string name = ReadValidText("Enter device name: ", Validator.ValidateName);

                string ip = ReadValidText("Enter IP address: ", Validator.ValidateIp);

                DeviceStatus status = ReadStatus();

                // Extra details for Sensor and Camera
                string detail = "";
                double reading = 0;

                if (type == DeviceType.Sensor)
                {
                    detail = ReadValidText(
                        "Enter sensor type (e.g. Temperature): ", Validator.ValidateSensorType);

                    reading = ReadDouble("Enter current reading (e.g. 25.5): ");
                }
                else if (type == DeviceType.Camera)
                {
                    detail = ReadValidText(
                        "Enter resolution (e.g. 1080p): ",
                        text => Validator.ValidateText(text, "Resolution"));
                }

                // The factory creates the correct device class
                Device device = DeviceFactory.CreateDevice(
                    type, id, name, ip, status, detail, reading);

                manager.AddDevice(device);
                Console.WriteLine("Device added successfully.");
            }
            catch (InvalidDeviceDataException ex)
            {
                Console.WriteLine("Invalid data: " + ex.Message);
            }
            catch (DuplicateDeviceException ex)
            {
                Console.WriteLine("Duplicate: " + ex.Message);
            }
        }

        private void UpdateStatus()
        {
            try
            {
                int id = ReadInt("Enter device ID: ");
                DeviceStatus status = ReadStatus();

                manager.UpdateStatus(id, status);
                Console.WriteLine("Status updated successfully.");
            }
            catch (DeviceNotFoundException ex)
            {
                Console.WriteLine("Not found: " + ex.Message);
            }
        }

        private void ViewDevices()
        {
            manager.ViewDevices();
        }

        private void SearchDevice()
        {
            int id = ReadInt("Enter device ID to search: ");

            Device? device = manager.SearchDevice(id);

            if (device == null)
            {
                Console.WriteLine($"No device found with ID {id}.");
            }
            else
            {
                Console.WriteLine("Device found:");
                Console.WriteLine(device);
            }
        }

        private void SortDevices()
        {
            manager.SortDevices();
            Console.WriteLine("Devices sorted by name:");
            manager.ViewDevices();
        }

        private void SaveDevices()
        {
            try
            {
                manager.SaveDevices();
                Console.WriteLine("Devices saved to devices.json");
            }
            catch (DataStorageException ex)
            {
                Console.WriteLine("Save failed: " + ex.Message);
            }
        }

        private void LoadDevices()
        {
            try
            {
                manager.LoadDevices();
                Console.WriteLine("Load finished. Choose 3 to view devices.");
            }
            catch (DataStorageException ex)
            {
                Console.WriteLine("Load failed: " + ex.Message);
            }
        }
        private void ExportReport()
        {
            if (manager.DeviceCount == 0)
            {
                Console.WriteLine("No devices to export.");
                return;
            }

            try
            {
                manager.ExportReport();
                Console.WriteLine("Report saved to report.csv");
            }
            catch (DataStorageException ex)
            {
                Console.WriteLine("Export failed: " + ex.Message);
            }
        }

        // Keep asking until the text passes the given validation
        private string ReadValidText(string message, Func<string?, string> validate)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                // Stop the program if input is closed
                if (input == null)
                {
                    Environment.Exit(0);
                }

                try
                {
                    return validate(input);
                }
                catch (InvalidDeviceDataException ex)
                {
                    Console.WriteLine("Invalid data: " + ex.Message);
                }
            }
        }

        // Keep asking until the ID is a positive number
        private int ReadId()
        {
            while (true)
            {
                int id = ReadInt("Enter device ID: ");

                try
                {
                    return Validator.ValidateId(id);
                }
                catch (InvalidDeviceDataException ex)
                {
                    Console.WriteLine("Invalid data: " + ex.Message);
                }
            }
        }

        // Keep asking until the user enters a valid whole number
        private int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                // Stop the program if input is closed
                if (input == null)
                {
                    Environment.Exit(0);
                }

                if (int.TryParse(input, out int number))
                {
                    return number;
                }

                Console.WriteLine("Please enter a valid number.");
            }
        }

        // Keep asking until the user enters a valid decimal number
        private double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                // Stop the program if input is closed
                if (input == null)
                {
                    Environment.Exit(0);
                }

                if (double.TryParse(input, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double number))
                {
                    return number;
                }

                Console.WriteLine("Please enter a valid number (example: 25.5).");
            }
        }

        // Let the user pick the device type from a numbered list
        private DeviceType ReadDeviceType()
        {
            while (true)
            {
                Console.WriteLine("Select device type: 1. Network  2. Sensor  3. Camera");
                Console.Write("Enter choice: ");
                string? input = Console.ReadLine();

                // Stop the program if input is closed
                if (input == null)
                {
                    Environment.Exit(0);
                }

                switch (input.Trim())
                {
                    case "1":
                        return DeviceType.Network;
                    case "2":
                        return DeviceType.Sensor;
                    case "3":
                        return DeviceType.Camera;
                    default:
                        Console.WriteLine("Invalid type. Enter 1, 2 or 3.");
                        break;
                }
            }
        }

        // Let the user pick a status from a numbered list
        private DeviceStatus ReadStatus()
        {
            while (true)
            {
                Console.WriteLine("Select status: 1. Online  2. Offline  3. Maintenance");
                Console.Write("Enter choice: ");
                string? input = Console.ReadLine();

                // Stop the program if input is closed
                if (input == null)
                {
                    Environment.Exit(0);
                }

                switch (input.Trim())
                {
                    case "1":
                        return DeviceStatus.Online;
                    case "2":
                        return DeviceStatus.Offline;
                    case "3":
                        return DeviceStatus.Maintenance;
                    default:
                        Console.WriteLine("Invalid status. Enter 1, 2 or 3.");
                        break;
                }
            }
        }
    }
}