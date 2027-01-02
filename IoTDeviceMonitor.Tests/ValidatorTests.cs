using IoTDeviceMonitor;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace IoTDeviceMonitor.Tests
{
    public class ValidatorTests
    {
        [Theory]
        [InlineData("192.168.1.1")]
        [InlineData("10.0.0.255")]
        [InlineData("0.0.0.0")]
        public void ValidateIp_ValidAddress_ReturnsSameAddress(string ip)
        {
            string result = Validator.ValidateIp(ip);

            Assert.Equal(ip, result);
        }

        [Theory]
        [InlineData("999.1.1.1")]
        [InlineData("192.168.1")]
        [InlineData("abc.1.1.1")]
        [InlineData("1")]
        [InlineData("")]
        public void ValidateIp_InvalidAddress_ThrowsInvalidDeviceDataException(string ip)
        {
            Assert.Throws<InvalidDeviceDataException>(() => Validator.ValidateIp(ip));
        }

        [Fact]
        public void ValidateName_OnlyNumbers_ThrowsInvalidDeviceDataException()
        {
            Assert.Throws<InvalidDeviceDataException>(() => Validator.ValidateName("22"));
        }
    }
}