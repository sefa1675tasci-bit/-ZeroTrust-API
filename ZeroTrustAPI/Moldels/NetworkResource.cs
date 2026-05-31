namespace ZeroTrustAPI.Models
{
    
    public class NetworkResource
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;        
        public string Path { get; set; } = string.Empty;      
        public string RequiredRole { get; set; } = string.Empty; 
        public bool IsSensitive { get; set; }                    
        public int AccessCount { get; set; } = 0;                
        public int BlockedAccessCount { get; set; } = 0;        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

       
        public ICollection<ActivityLog> AccessLogs { get; set; }
            = new List<ActivityLog>();
    }
}