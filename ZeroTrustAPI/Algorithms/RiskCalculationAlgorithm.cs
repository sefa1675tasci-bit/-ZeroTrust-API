using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.Enums;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Algorithms
{
    public class RiskCalculationAlgorithm
    {
        private readonly AppDbContext _context;

        public RiskCalculationAlgorithm(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<RiskResult> CalculateAsync(
            AppUser user, string ipAddress, string resourcePath)
        {
            var result = new RiskResult();
            var profile = await _context.BehaviorProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            
            var currentHour = DateTime.Now.Hour;
            if (profile != null)
            {
                if (currentHour < profile.TypicalLoginHourStart ||
                    currentHour > profile.TypicalLoginHourEnd)
                {
                    result.Score += 20;
                    result.Reasons.Add("Mesai saati disi erisim");
                }
            }

           
            if (!string.IsNullOrEmpty(user.LastLoginIp) &&
                user.LastLoginIp != ipAddress)
            {
                result.Score += 25;
                result.Reasons.Add("Farkli IP adresinden baglanma");
            }

            
            if (user.FailedLoginCount >= 3)
            {
                result.Score += 30;
                result.Reasons.Add($"{user.FailedLoginCount} basarisiz giris denemesi");
            }

            
            if (user.Status == UserStatus.Suspended)
            {
                result.Score += 50;
                result.Reasons.Add("Hesap askiya alinmis");
            }

            
            var recentRequestCount = await _context.ActivityLogs
                .CountAsync(l =>
                    l.UserId == user.Id &&
                    l.Timestamp >= DateTime.Now.AddHours(-1));

            if (recentRequestCount > 100)
            {
                result.Score += 35;
                result.Reasons.Add($"Son 1 saatte {recentRequestCount} istek");
            }

            
            var resource = await _context.NetworkResources
                .FirstOrDefaultAsync(r => r.Path == resourcePath);

            if (resource != null && resource.IsSensitive)
            {
                result.Score += 15;
                result.Reasons.Add("Hassas kaynaga erisim");
            }

           
            result.Level = result.Score switch
            {
                <= 30 => RiskLevel.Low,
                <= 60 => RiskLevel.Medium,
                <= 80 => RiskLevel.High,
                _ => RiskLevel.Critical
            };

            
            result.Decision = result.Level switch
            {
                RiskLevel.Low => AccessDecision.Allowed,
                RiskLevel.Medium => AccessDecision.Allowed,
                RiskLevel.High => AccessDecision.RequiresMFA,
                RiskLevel.Critical => AccessDecision.Quarantined,
                _ => AccessDecision.Denied
            };

            return result;
        }

        
        public async Task UpdateUserRiskScoreAsync(AppUser user, int additionalScore)
        {
            user.RiskScore = Math.Min(100, user.RiskScore + additionalScore);
            await _context.SaveChangesAsync();
        }
    }

    
    public class RiskResult
    {
        public int Score { get; set; } = 0;
        public RiskLevel Level { get; set; } = RiskLevel.Low;
        public AccessDecision Decision { get; set; } = AccessDecision.Allowed;
        public List<string> Reasons { get; set; } = new();
    }
}