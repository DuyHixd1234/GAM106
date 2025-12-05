using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class BackupService
    {
        private readonly ApplicationDbContext _db;
        private readonly string backupFolder;

        public BackupService(ApplicationDbContext db)
        {
            _db = db;
            backupFolder = Path.Combine(Directory.GetCurrentDirectory(), "Backup");

            if (!Directory.Exists(backupFolder))
                Directory.CreateDirectory(backupFolder);
        }

        public void BackupUsers()
        {
            var users = _db.Users
                .Select(x => new
                {
                    x.userId,
                    x.username,
                    x.Email,
                    x.regionId,
                    x.roleId,
                    x.linkAvatar,
                    x.IsDeleted
                })
                .ToList();

            var json = JsonSerializer.Serialize(
                users,
                new JsonSerializerOptions { WriteIndented = true }
            );

            string path = Path.Combine(backupFolder, "users.json");
            File.WriteAllText(path, json);
        }
    }
}
