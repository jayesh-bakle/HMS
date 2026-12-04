using System;
using System.IO;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Backup
{
    public class BackupService : IBackupService
    {
        private const string BackupDirectory = "~/AppData/Local/MediCoreHMS/Backups";
        private readonly IConfiguration _configuration;

        public BackupService(IConfiguration configuration)
        {
            _configuration = configuration;
            // Ensure backup directory exists
            var backupDir = Environment.ExpandEnvironmentVariables(BackupDirectory);
            if (!Directory.Exists(backupDir))
                Directory.CreateDirectory(backupDir);
        }

        public async Task<bool> CreateBackupAsync()
        {
            try
            {
                var backupDir = Environment.ExpandEnvironmentVariables(BackupDirectory);
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupPath = Path.Combine(backupDir, $"MediCoreHMS_Backup_{timestamp}.sql");

                // Read the database schema and create backup
                var schemaPath = "D:/HMS/MediCoreHMS/MediCoreHMS_Database_Schema.sql";

                if (File.Exists(schemaPath))
                {
                    // Copy and timestamp the schema file
                    var backupContent = await File.ReadAllTextAsync(schemaPath);
                    var timestampedContent = $"-- Backup created: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{backupContent}";
                    
                    await File.WriteAllTextAsync(backupPath, timestampedContent);
                    
                    // Add timestamp info
                    var infoPath = backupPath + ".info";
                    var info = new BackupInfo
                    {
                        Path = backupPath,
                        Timestamp = DateTime.Now,
                        Size = new FileInfo(backupPath).Length,
                        IsValid = true,
                        Description = "Database schema backup"
                    };

                    var infoJson = System.Text.Json.JsonSerializer.Serialize(info);
                    await File.WriteAllTextAsync(infoPath, infoJson);

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Backup failed: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RestoreBackupAsync()
        {
            try
            {
                var backupDir = Environment.ExpandEnvironmentVariables(BackupDirectory);
                var backupFiles = Directory.GetFiles(backupDir, "*.sql")
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .ToList();

                if (backupFiles.Count > 0)
                {
                    var latestBackup = backupFiles.First();
                    var restoreContent = await File.ReadAllTextAsync(latestBackup);
                    
                    // In a real implementation, this would execute the SQL script
                    // against the PostgreSQL database
                    // For now, we'll just log it
                    Console.WriteLine($"Would restore from: {latestBackup}");
                    Console.WriteLine($"Backup content length: {restoreContent.Length} characters");
                    
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Restore failed: {ex.Message}");
                return false;
            }
        }

        public async Task<string> GetLastBackupPathAsync()
        {
            var backupDir = Environment.ExpandEnvironmentVariables(BackupDirectory);

            if (Directory.Exists(backupDir))
            {
                var backupFiles = Directory.GetFiles(backupDir, "*.sql")
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .ToList();

                if (backupFiles.Count > 0)
                {
                    var latestBackup = backupFiles.First();
                    var infoPath = latestBackup + ".info";

                    if (File.Exists(infoPath))
                    {
                        var infoJson = await File.ReadAllTextAsync(infoPath);
                        var info = System.Text.Json.JsonSerializer.Deserialize<BackupInfo>(infoJson);
                        return info?.Path;
                    }

                    return latestBackup;
                }
            }

            return null;
        }

        public async Task<IEnumerable<BackupInfo>> ListBackupsAsync()
        {
            var result = new List<BackupInfo>();
            var backupDir = Environment.ExpandEnvironmentVariables(BackupDirectory);

            if (Directory.Exists(backupDir))
            {
                var backupFiles = Directory.GetFiles(backupDir, "*.sql")
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .ToList();

                foreach (var file in backupFiles)
                {
                    var infoPath = file + ".info";

                    if (File.Exists(infoPath))
                    {
                        var infoJson = await File.ReadAllTextAsync(infoPath);
                        var info = System.Text.Json.JsonSerializer.Deserialize<BackupInfo>(infoJson);
                        if (info != null)
                            result.Add(info);
                    }
                    else
                    {
                        // Create basic info without .info file
                        result.Add(new BackupInfo
                        {
                            Path = file,
                            Timestamp = File.GetLastWriteTime(file),
                            Size = new FileInfo(file).Length,
                            IsValid = File.Exists(file.Replace(".sql", ".bak")),
                            Description = "Schema backup"
                        });
                    }
                }
            }

            return result;
        }
    }
}
