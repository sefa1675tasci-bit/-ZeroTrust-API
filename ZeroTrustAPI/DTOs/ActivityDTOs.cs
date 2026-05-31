using ZeroTrustAPI.Enums;

namespace ZeroTrustAPI.DTOs
{
    public class ActivityLogDTO
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public bool IsSuccessful { get; set; }
        public string Decision { get; set; } = string.Empty;
        public int RiskScore { get; set; }
        public string? AnomalyReason { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ResourceAccessDTO
    {
        public string ResourcePath { get; set; } = string.Empty;
        public string DeviceInfo { get; set; } = string.Empty;
        public ActivityType ActivityType { get; set; }
    }

    public class AlertDTO
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActionTaken { get; set; } = string.Empty;
        public int RiskScore { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}