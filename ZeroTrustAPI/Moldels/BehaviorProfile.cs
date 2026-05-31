namespace ZeroTrustAPI.Models
{
    // Kullanıcının normal davranış profili
    // ESP'nin "normal tolerans aralığı" gibi
    public class BehaviorProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }

        
        public int TypicalLoginHourStart { get; set; } = 8;   
        public int TypicalLoginHourEnd { get; set; } = 18;    

        
        public string TypicalIpRange { get; set; } = string.Empty; 

        
        public string TypicalCountry { get; set; } = string.Empty; 

        
        public int AverageDailyRequests { get; set; } = 0;

        
        public string TypicalResources { get; set; } = string.Empty;

        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}