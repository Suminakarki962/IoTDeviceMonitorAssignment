using IoTDeviceMonitor;
using Xunit;

namespace IoTDeviceMonitor.Tests
{
    public class DeviceTests
    {
        [Fact]
        public void Constructor_ValidData_SetsProperties()
        {
            Device device = new Device(1, "Router01", "192.168.1.1", DeviceStatus.Online);

            Assert.Equal(1, device.DeviceId);
            Assert.Equal("Router01", device.DeviceName);
            Assert.Equal("192.168.1.1", device.IpAddress);
            Assert.Equal(DeviceStatus.Online, device.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Constructor_InvalidId_ThrowsInvalidDeviceDataException(int badId)
        {
            Assert.Throws<InvalidDeviceDataException>(() =>
                new Device(badId, "Router01", "192.168.1.1", DeviceStatus.Online));
        }

        [Fact]
        public void ChangeStatus_UpdatesStatus()
        {
            Device device = new Device(1, "Router01", "192.168.1.1", DeviceStatus.Online);

            device.ChangeStatus(DeviceStatus.Offline);

            Assert.Equal(DeviceStatus.Offline, device.Status);
        }
    }
}