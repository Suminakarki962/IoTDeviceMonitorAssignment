using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    // Thrown when saving or loading the data file fails
    public class DataStorageException : Exception
    {
        public DataStorageException(string message)
            : base(message)
        {
        }
    }
}
