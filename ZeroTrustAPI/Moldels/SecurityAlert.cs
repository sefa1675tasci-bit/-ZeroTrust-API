using ZeroTrustAPI.Enums;

namespace ZeroTrustAPI.Models
{
    
    public class SecurityAlert
    {
        public int Id { get; set; }
        public int ActivityLogId { get; set; }
        public ActivityLog? ActivityLog { get; set; }
        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }
        public AlertLevel Level { get; set; }           
        public AlertStatus Status { get; set; }         
        public string Description { get; set; } = string.Empty; 
        public string ActionTaken { get; set; } = string.Empty; 
        public int RiskScore { get; set; }              
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }
    }
}