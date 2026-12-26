namespace IoTDeviceMonitor
{
    // Singleton: only one Logger object exists in the whole program
    public class Logger
    {
        // The one and only instance
        private static readonly Logger instance = new Logger();

        private readonly string logPath = "logs.txt";

        private readonly object lockObject = new object();

        // Private constructor: other classes cannot create a new Logger
        private Logger()
        {
        }

        // Everyone uses Logger.Instance to get the same logger
        public static Logger Instance
        {
            get { return instance; }
        }

        public void WriteLog(string message)
        {
            string logMessage = $"{DateTime.Now} - {message}{Environment.NewLine}";

            try
            {
                lock (lockObject)
                {
                    File.AppendAllText(logPath, logMessage);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Logging must never crash the program
                Console.WriteLine("Warning: could not write to the log file.");
            }
        }
    }
}