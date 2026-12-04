using System;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Backup
{
    public interface IBackupService
    {
        Task<bool> CreateBackupAsync();
        Task<bool> RestoreBackupAsync();
        Task<string> GetLastBackupPathAsync();
        Task<IEnumerable<BackupInfo>> ListBackupsAsync();
    }

    public class BackupInfo
    {
        public string Path { get; set; }
        public DateTime Timestamp { get; set; }
        public long Size { get; set; }
        public bool IsValid { get; set; }
        public string Description { get; set; }
    }
}
