using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Device> Devices { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<BehaviorProfile> BehaviorProfiles { get; set; }
        public DbSet<SecurityAlert> SecurityAlerts { get; set; }
        public DbSet<NetworkResource> NetworkResources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            

            
            modelBuilder.Entity<NetworkResource>().HasData(
                new NetworkResource
                {
                    Id = 1,
                    Name = "HR Veritabanı",
                    Path = "/hr/database",
                    RequiredRole = "HRManager",
                    IsSensitive = true
                },
                new NetworkResource
                {
                    Id = 2,
                    Name = "Finans Sistemi",
                    Path = "/finance/system",
                    RequiredRole = "FinanceManager",
                    IsSensitive = true
                },
                new NetworkResource
                {
                    Id = 3,
                    Name = "Genel Dosya Sunucusu",
                    Path = "/files/general",
                    RequiredRole = "Employee",
                    IsSensitive = false
                },
                new NetworkResource
                {
                    Id = 4,
                    Name = "Yonetim Paneli",
                    Path = "/admin/panel",
                    RequiredRole = "Admin",
                    IsSensitive = true
                },
                new NetworkResource
                {
                    Id = 5,
                    Name = "Proje Yonetim Sistemi",
                    Path = "/projects",
                    RequiredRole = "Employee",
                    IsSensitive = false
                }
            );
        }
    }
}