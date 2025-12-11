using Microsoft.EntityFrameworkCore;
using CloudStorage.Models;

namespace CloudStorage.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<StorageFile> Files { get; set; }
        public DbSet<Folder> Folders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.user_id);
                entity.Property(e => e.username).IsRequired();
                entity.Property(e => e.email).IsRequired();
                entity.Property(e => e.password).IsRequired();
            });

            modelBuilder.Entity<StorageFile>(entity =>
            {
                entity.HasKey(e => e.file_id);
                entity.Property(e => e.file_name).IsRequired();
            });

            modelBuilder.Entity<Folder>(entity =>
            {
                entity.HasKey(e => e.folder_id);
                entity.Property(e => e.folder_name).IsRequired();
            });
        }
    }
}

