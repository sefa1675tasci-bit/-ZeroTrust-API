using Microsoft.AspNetCore.Identity;
using ZeroTrustAPI.Enums;

namespace ZeroTrustAPI.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public UserStatus Status { get; set; } = UserStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? LastLoginAt { get; set; }
        public string? LastLoginIp { get; set; }
        public int RiskScore { get; set; } = 0;
        public int FailedLoginCount { get; set; } = 0;

        
        public ICollection<ActivityLog> ActivityLogs { get; set; }
            = new List<ActivityLog>();

        
        public BehaviorProfile? BehaviorProfile { get; set; }
    }
}