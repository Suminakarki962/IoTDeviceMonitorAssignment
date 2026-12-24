using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    // Logger class for recording important events
    public static class Logger
    {
        public static void WriteLog(string message)
        {
            string logMessage =
                $"{DateTime.Now} - {message}\n";

            File.AppendAllText("logs.txt", logMessage);
        }
    } 
}
