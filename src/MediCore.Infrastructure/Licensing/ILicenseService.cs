using System;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Licensing
{
    public interface ILicenseService
    {
        Task<bool> ValidateLicenseAsync(string licenseKey);
        Task<bool> ActivateLicenseAsync(string licenseKey);
        Task<bool> DeactivateLicenseAsync();
        string GetMachineCode();
        LicenseStatus GetLicenseStatus();
    }

    public enum LicenseStatus
    {
        None,
        Trial,
        Active,
        Expired,
        Invalid,
        ServerError
    }
}
