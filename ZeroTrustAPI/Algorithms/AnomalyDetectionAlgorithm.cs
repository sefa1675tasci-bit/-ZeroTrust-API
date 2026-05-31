using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Algorithms
{
    public class AnomalyDetectionAlgorithm
    {
        private readonly AppDbContext _context;

        public AnomalyDetectionAlgorithm(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<AnomalyResult> DetectAsync(
            AppUser user, string ipAddress)
        {
            var result = new AnomalyResult();
            var profile = await _context.BehaviorProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile == null)
            {
                result.IsAnomaly = false;
                return result;
            }

           
            var currentHour = DateTime.Now.Hour;
            if (currentHour < profile.TypicalLoginHourStart ||
                currentHour > profile.TypicalLoginHourEnd)
            {
                result.IsAnomaly = true;
                result.Anomalies.Add(new AnomalyDetail
                {
                    Type = "Zaman Anomalisi",
                    Description = $"Normal saatler: " +
                        $"{profile.TypicalLoginHourStart}:00 - " +
                        $"{profile.TypicalLoginHourEnd}:00. " +
                        $"Simdi: {currentHour}:00",
                    RiskPoints = 20
                });
            }

            
            if (!string.IsNullOrEmpty(user.LastLoginIp) &&
                user.LastLoginIp != ipAddress)
            {
                result.IsAnomaly = true;
                result.Anomalies.Add(new AnomalyDetail
                {
                    Type = "IP Anomalisi",
                    Description = $"Bilinen IP: {user.LastLoginIp}. " +
                        $"Simdi: {ipAddress}",
                    RiskPoints = 25
                });
            }

            
            var lastHourRequests = await _context.ActivityLogs
                .CountAsync(l =>
                    l.UserId == user.Id &&
                    l.Timestamp >= DateTime.Now.AddHours(-1));

            if (lastHourRequests > profile.AverageDailyRequests / 8)
            {
                result.IsAnomaly = true;
                result.Anomalies.Add(new AnomalyDetail
                {
                    Type = "Istek Sayisi Anomalisi",
                    Description = $"Son 1 saatte {lastHourRequests} istek. " +
                        $"Normal ortalama: {profile.AverageDailyRequests / 8}",
                    RiskPoints = 35
                });
            }

            
            if (user.FailedLoginCount >= 5)
            {
                result.IsAnomaly = true;
                result.Anomalies.Add(new AnomalyDetail
                {
                    Type = "Brute Force Siparisi",
                    Description = $"{user.FailedLoginCount} basarisiz giris denemesi",
                    RiskPoints = 50
                });
            }

            result.TotalRiskPoints = result.Anomalies.Sum(a => a.RiskPoints);
            return result;
        }

        
        public async Task UpdateBehaviorProfileAsync(AppUser user)
        {
            var profile = await _context.BehaviorProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile == null) return;

            
            var avgRequests = await _context.ActivityLogs
                .Where(l =>
                    l.UserId == user.Id &&
                    l.Timestamp >= DateTime.Now.AddDays(-30))
                .CountAsync();

            profile.AverageDailyRequests = avgRequests / 30;
            profile.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }

    public class AnomalyResult
    {
        public bool IsAnomaly { get; set; } = false;
        public List<AnomalyDetail> Anomalies { get; set; } = new();
        public int TotalRiskPoints { get; set; } = 0;
    }

    public class AnomalyDetail
    {
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int RiskPoints { get; set; }
    }
}