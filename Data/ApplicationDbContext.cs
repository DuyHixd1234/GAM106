using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Region> Regions { get; set; } = null!;
        public DbSet<GameLevel> GameLevels { get; set; } = null!;
        public DbSet<Question> Questions { get; set; } = null!;
        public DbSet<LevelResult> LevelResults { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Region>().ToTable("Regions");
            modelBuilder.Entity<Role>().ToTable("Roles");

            // Seed Region
            modelBuilder.Entity<Region>().HasData(
                new Region { regionId = 1, Name = "Region1" },
                new Region { regionId = 2, Name = "Region2" }
            );

            // Seed Role
            modelBuilder.Entity<Role>().HasData(
                new Role { roleId = 1, Name = "Admin" },
                new Role { roleId = 2, Name = "User" }
            );

            // Seed User test
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    userId = 1,
                    username = "user1",
                    Email = "user1@mail.com",
                    Password = "123456",
                    regionId = 1,
                    linkAvatar = "avatar1.png",
                    roleId = 1,
                    IsDeleted = false,
                    otp = 0
                },
                new User
                {
                    userId = 2,
                    username = "user2",
                    Email = "user2@mail.com",
                    Password = "123456",
                    regionId = 2,
                    linkAvatar = "avatar2.png",
                    roleId = 2,
                    IsDeleted = false,
                    otp = 0
                }
            );
        }
    }
}