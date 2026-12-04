using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace MediCore.Infrastructure.Licensing
{
    public class LicenseValidator : ILicenseService
    {
        private const string LicenseFileName = "licenses.txt";
        private readonly string _licensePath;

        public LicenseValidator()
        {
            _licensePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MediCoreHMS",
                LicenseFileName);
        }

        public async Task<bool> ValidateLicenseAsync(string licenseKey)
        {
            // Validate license key format and activate if valid
            if (string.IsNullOrWhiteSpace(licenseKey))
                return false;

            var isValid = FormatCheck(licenseKey) && ChecksumVerify(licenseKey);
            
            if (isValid)
            {
                await SaveLicenseAsync(licenseKey);
            }

            return isValid;
        }

        public async Task<bool> ActivateLicenseAsync(string licenseKey)
        {
            return await ValidateLicenseAsync(licenseKey);
        }

        public async Task<bool> DeactivateLicenseAsync()
        {
            if (File.Exists(_licensePath))
            {
                File.Delete(_licensePath);
                return true;
            }
            return false;
        }

        public string GetMachineCode()
        {
            // Generate hardware-based machine identifier
            var machineId = "";
            try
            {
                using var manager = new ManagementClass("Win32_ComputerSystem");
                var collection = manager.GetInstances();
                foreach (var obj in collection)
                {
                    machineId += obj.Manufacturer;
                    machineId += obj.Model;
                    break;
                }
            }
            catch { }

            // Add hardware hashes
            try
            {
                using var crypto = new SHA256CryptoServiceProvider();
                var computerName = System.Environment.MachineName;
                var bytes = System.Text.Encoding.UTF8.GetBytes(computerName);
                var hash = crypto.ComputeHash(bytes);
                machineId += BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
            catch { }

            return machineId;
        }

        public LicenseStatus GetLicenseStatus()
        {
            if (!File.Exists(_licensePath))
                return LicenseStatus.None;

            try
            {
                var content = File.ReadAllText(_licensePath);
                // Parse license key from file
                var parts = content.Split('|');
                if (parts.Length >= 2)
                {
                    var key = parts[0];
                    var expiry = long.Parse(parts[1]);
                    var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                    if (now < expiry)
                        return LicenseStatus.Active;
                    else
                        return LicenseStatus.Expired;
                }
            }
            catch { return LicenseStatus.Invalid; }

            return LicenseStatus.None;
        }

        private bool FormatCheck(string licenseKey)
        {
            // License key format: XXXXX-XXXXX-XXXXX-XXXXX-XXXXX
            var parts = licenseKey.Split('-');
            return parts.Length == 5 && parts.All(p => p.Length == 5);
        }

        private bool ChecksumVerify(string licenseKey)
        {
            // Simple checksum verification
            var parts = licenseKey.Split('-');
            var data = string.Join("", parts);
            var checksum = data.Substring(data.Length - 5);
            var calculated = ComputeSimpleChecksum(data.Substring(0, data.Length - 5));
            return checksum == calculated;
        }

        private string ComputeSimpleChecksum(string input)
        {
            var sum = input.Sum(b => b);
            return ((sum % 97) + 10).ToString().Substring(1);
        }

        private async Task SaveLicenseAsync(string licenseKey)
        {
            // Ensure directory exists
            var dir = Path.GetDirectoryName(_licensePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            // Generate expiry (30 days from now)
            var expiry = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeSeconds();
            var machineCode = GetMachineCode();
            
            var licenseData = $"{licenseKey}|{expiry}";
            await File.WriteAllTextAsync(_licensePath, licenseData);
        }
    }
}
