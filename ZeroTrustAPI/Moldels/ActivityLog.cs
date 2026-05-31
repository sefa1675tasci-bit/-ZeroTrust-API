using ZeroTrustAPI.Enums;

namespace ZeroTrustAPI.Models
{
    
    public class ActivityLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }
        public int? DeviceId { get; set; }
        public Device? Device { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;    
        public ActivityType ActivityType { get; set; }          
        public string Resource { get; set; } = string.Empty;   
        public bool IsSuccessful { get; set; }                  
        public AccessDecision Decision { get; set; }            
        public int RiskScore { get; set; }                      
        public string? AnomalyReason { get; set; }             
        public DateTime Timestamp { get; set; } = DateTime.Now;

        
        public SecurityAlert? Alert { get; set; }
    }
}