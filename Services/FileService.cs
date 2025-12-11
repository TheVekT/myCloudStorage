using CloudStorage.Models;
using CloudStorage.Data;

namespace CloudStorage.Services
{
    public static class FileService
    {
        public static async void AddDefaultFiles(int userId, AppDbContext context)
        {
            var readmeFile = new StorageFile
            {
                user_id = userId,
                folder_id = 1,
                file_name = "readme",
                file_type = ".md",
                file_size = 512,
                created_at = DateTime.UtcNow,
                is_deleted = false,
                deleted_at = DateTime.MinValue
            };

            var welcomeFile = new StorageFile
            {
                user_id = userId,
                folder_id = 1,
                file_name = "welcome",
                file_type = ".txt",
                file_size = 256,
                created_at = DateTime.UtcNow,
                is_deleted = false,
                deleted_at = DateTime.MinValue
            };

            context.Files.Add(readmeFile);
            context.Files.Add(welcomeFile);
            await context.SaveChangesAsync();
        }
    }
}
