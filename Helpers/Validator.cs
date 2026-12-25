namespace IoTDeviceMonitor
{
    /// <summary>
    /// All input validation lives here so the rules are the same everywhere
    /// (keyboard input today, JSON file input later).
    /// </summary>
    public static class Validator
    {
        // ID must be a positive number
        public static int ValidateId(int id)
        {
            if (id <= 0)
            {
                throw new InvalidDeviceDataException(
                    "Device ID must be a positive number.");
            }

            return id;
        }

        // Name must not be empty and not too long
        public static string ValidateName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidDeviceDataException(
                    "Device name cannot be empty.");
            }

            string trimmed = name.Trim();

            if (trimmed.Length > 50)
            {
                throw new InvalidDeviceDataException(
                    "Device name cannot be longer than 50 characters.");
            }

            // Name must have at least one letter (numbers only, like "22", is not allowed)
            bool hasLetter = false;

            foreach (char c in trimmed)
            {
                if (char.IsLetter(c))
                {
                    hasLetter = true;
                }
            }

            if (!hasLetter)
            {
                throw new InvalidDeviceDataException(
                    "Device name must contain at least one letter (example: Router01).");
            }

            return trimmed;
        }

        // IP must be exactly four numbers (0-255) separated by dots, e.g. 192.168.1.10
        // Checked manually because System.Net.IPAddress.TryParse wrongly accepts
        // short forms such as "1" or "192.168.1".
        public static string ValidateIp(string? ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new InvalidDeviceDataException(
                    "IP address cannot be empty.");
            }

            string[] parts = ip.Trim().Split('.');

            // Must have exactly 4 parts
            if (parts.Length != 4)
            {
                throw new InvalidDeviceDataException(
                    $"'{ip}' is not a valid IPv4 address (example: 192.168.1.10).");
            }

            foreach (string part in parts)
            {
                // Each part must be 1-3 digits and a number from 0 to 255
                if (part.Length == 0 || part.Length > 3 ||
                    !byte.TryParse(part, System.Globalization.NumberStyles.None,
                                   System.Globalization.CultureInfo.InvariantCulture, out _))
                {
                    throw new InvalidDeviceDataException(
                        $"'{ip}' is not a valid IPv4 address (example: 192.168.1.10).");
                }
            }

            return ip.Trim();
        }
        // Text such as sensor type or resolution must not be empty or too long
        public static string ValidateText(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidDeviceDataException(
                    $"{fieldName} cannot be empty.");
            }

            string trimmed = value.Trim();

            if (trimmed.Length > 30)
            {
                throw new InvalidDeviceDataException(
                    $"{fieldName} cannot be longer than 30 characters.");
            }

            return trimmed;

        }
        // Sensor type must be words (letters and spaces only), e.g. "Temperature"
        public static string ValidateSensorType(string? sensorType)
        {
            if (string.IsNullOrWhiteSpace(sensorType))
            {
                throw new InvalidDeviceDataException(
                    "Sensor type cannot be empty.");
            }

            string trimmed = sensorType.Trim();

            if (trimmed.Length > 30)
            {
                throw new InvalidDeviceDataException(
                    "Sensor type cannot be longer than 30 characters.");
            }

            foreach (char c in trimmed)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    throw new InvalidDeviceDataException(
                        "Sensor type must contain only letters (example: Temperature).");
                }
            }

            return trimmed;
        }
    }
}