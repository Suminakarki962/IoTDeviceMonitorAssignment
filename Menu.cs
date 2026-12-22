using System;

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
                    case "0":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number from 0 to 7.");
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
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        private void AddDevice()
        {
            try
            {
                int id = ReadInt("Enter device ID: ");

                Console.Write("Enter device name: ");
                string? name = Console.ReadLine();

                Console.Write("Enter IP address: ");
                string? ip = Console.ReadLine();

                DeviceStatus status = ReadStatus();

                // The Device constructor validates the data
                NetworkDevice device = new NetworkDevice(id, name!, ip!, status);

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