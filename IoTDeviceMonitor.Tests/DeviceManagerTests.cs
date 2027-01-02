using IoTDeviceMonitor;
using Xunit;

namespace IoTDeviceMonitor.Tests
{
    public class DeviceManagerTests
    {
        // Helper: creates a simple device for the tests
        private Device CreateDevice(int id, string name, string ip)
        {
            return new Device(id, name, ip, DeviceStatus.Online);
        }

        [Fact]
        public void AddDevice_NewDevice_IncreasesCount()
        {
            DeviceManager manager = new DeviceManager();

            manager.AddDevice(CreateDevice(1, "Router01", "192.168.1.1"));

            Assert.Equal(1, manager.DeviceCount);
        }

        [Fact]
        public void AddDevice_DuplicateId_ThrowsDuplicateDeviceException()
        {
            DeviceManager manager = new DeviceManager();
            manager.AddDevice(CreateDevice(1, "Router01", "192.168.1.1"));

            Assert.Throws<DuplicateDeviceException>(() =>
                manager.AddDevice(CreateDevice(1, "Switch01", "192.168.1.2")));
        }

        [Fact]
        public void SearchDevice_ExistingId_ReturnsDevice()
        {
            DeviceManager manager = new DeviceManager();
            manager.AddDevice(CreateDevice(1, "Router01", "192.168.1.1"));

            Device? found = manager.SearchDevice(1);

            Assert.NotNull(found);
            Assert.Equal("Router01", found!.DeviceName);
        }

        [Fact]
        public void SearchDevice_UnknownId_ReturnsNull()
        {
            DeviceManager manager = new DeviceManager();

            Device? found = manager.SearchDevice(99);

            Assert.Null(found);
        }

        [Fact]
        public void UpdateStatus_UnknownId_ThrowsDeviceNotFoundException()
        {
            DeviceManager manager = new DeviceManager();

            Assert.Throws<DeviceNotFoundException>(() =>
                manager.UpdateStatus(99, DeviceStatus.Offline));
        }

        [Fact]
        public void SortDevices_SortsByNameAlphabetically()
        {
            DeviceManager manager = new DeviceManager();
            manager.AddDevice(CreateDevice(1, "Switch01", "192.168.1.1"));
            manager.AddDevice(CreateDevice(2, "AccessPoint01", "192.168.1.2"));
            manager.AddDevice(CreateDevice(3, "Router01", "192.168.1.3"));

            manager.SortDevices();

            Assert.Equal("AccessPoint01", manager.Devices[0].DeviceName);
            Assert.Equal("Router01", manager.Devices[1].DeviceName);
            Assert.Equal("Switch01", manager.Devices[2].DeviceName);
        }
    }
}