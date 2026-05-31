namespace ZeroTrustAPI.Enums
{
    
    public enum RiskLevel
    {
        Low,        
        Medium,     
        High,       
        Critical    
    }

    
    public enum DeviceStatus
    {
        Active,      
        Suspicious,  
        Isolated,    
        Blocked      
    }

    
    public enum UserStatus
    {
        Active,
        Suspended,   
        Locked,      
        Blocked      
    }

    
    public enum ActivityType
    {
        Login,              
        Logout,             
        ResourceAccess,     
        FileDownload,       
        FileUpload,         
        SettingsChange,     
        PrivilegeEscalation 
    }


    public enum AlertLevel
    {
        Info,
        Warning,
        Critical
    }
    

    
    public enum AlertStatus
    {
        Open,      
        InProgress, 
        Resolved,   
        FalseAlarm  
    }

    
    public enum DeviceType
    {
        Desktop,
        Laptop,
        Mobile,
        Server,
        Unknown
    }

    
    public enum AccessDecision
    {
        Allowed,          
        Denied,            
        RequiresMFA,       
        Quarantined        
    }
}