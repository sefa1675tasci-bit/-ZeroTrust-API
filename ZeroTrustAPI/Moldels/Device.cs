using ZeroTrustAPI.Enums;

namespace ZeroTrustAPI.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;        
        public string MacAddress { get; set; } = string.Empty;  
        public string OperatingSystem { get; set; } = string.Empty; 
        public DeviceType Type { get; set; }                    
        public DeviceStatus Status { get; set; }                
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
        public DateTime? LastSeenAt { get; set; }
        public string LastIpAddress { get; set; } = string.Empty;
        public int RiskScore { get; set; } = 0;

        
        public ICollection<ActivityLog> ActivityLogs { get; set; }
            = new List<ActivityLog>();
    }
}