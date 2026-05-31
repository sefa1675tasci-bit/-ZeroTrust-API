using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.DTOs;
using ZeroTrustAPI.Enums;
using ZeroTrustAPI.Hubs;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Services
{
    public class ActivityService : IActivityService
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<SecurityHub> _hubContext;

        public ActivityService(
            AppDbContext context,
            IHubContext<SecurityHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        
        public async Task<AccessDecision> RequestAccessAsync(
            string userId, string ipAddress, ResourceAccessDTO dto)
        {
            var user = await _context.Users
                .Include(u => u.BehaviorProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return AccessDecision.Denied;

            
            var resource = await _context.NetworkResources
                .FirstOrDefaultAsync(r => r.Path == dto.ResourcePath);

            if (resource == null) return AccessDecision.Denied;

            
            int riskScore = 0;
            string? anomalyReason = null;

            
            var currentHour = DateTime.Now.Hour;
            if (user.BehaviorProfile != null)
            {
                if (currentHour < user.BehaviorProfile.TypicalLoginHourStart ||
                    currentHour > user.BehaviorProfile.TypicalLoginHourEnd)
                {
                    riskScore += 20;
                    anomalyReason = "Mesai saati disi erisim";
                }
            }

            
            if (!string.IsNullOrEmpty(user.LastLoginIp) &&
                user.LastLoginIp != ipAddress)
            {
                riskScore += 25;
                anomalyReason = (anomalyReason ?? "") + " | Farkli IP adresi";
            }

            
            if (resource.IsSensitive)
                riskScore += 15;

            
            AccessDecision decision;
            AlertLevel? alertLevel = null;

            if (riskScore <= 30)
            {
                decision = AccessDecision.Allowed;
            }
            else if (riskScore <= 60)
            {
                decision = AccessDecision.Allowed;
                alertLevel = AlertLevel.Warning;
            }
            else if (riskScore <= 80)
            {
                decision = AccessDecision.RequiresMFA;
                alertLevel = AlertLevel.Warning;
            }
            else
            {
                decision = AccessDecision.Quarantined;
                alertLevel = AlertLevel.Critical;

                
                user.Status = UserStatus.Suspended;
            }

            
            if (decision == AccessDecision.Allowed)
                resource.AccessCount++;
            else
                resource.BlockedAccessCount++;

            
            var log = new ActivityLog
            {
                UserId = userId,
                IpAddress = ipAddress,
                Country = "Turkey",
                ActivityType = dto.ActivityType,
                Resource = dto.ResourcePath,
                IsSuccessful = decision == AccessDecision.Allowed,
                Decision = decision,
                RiskScore = riskScore,
                AnomalyReason = anomalyReason,
                Timestamp = DateTime.Now
            };

            _context.ActivityLogs.Add(log);
            await _context.SaveChangesAsync();

            
            if (alertLevel.HasValue)
            {
                var alert = new SecurityAlert
                {
                    ActivityLogId = log.Id,
                    UserId = userId,
                    Level = alertLevel.Value,
                    Status = AlertStatus.Open,
                    Description = $"Yuksek riskli erisim: {anomalyReason}",
                    ActionTaken = decision.ToString(),
                    RiskScore = riskScore,
                    CreatedAt = DateTime.Now
                };

                _context.SecurityAlerts.Add(alert);
                await _context.SaveChangesAsync();

                
                await _hubContext.Clients.All.SendAsync("SecurityAlert", new
                {
                    Level = alertLevel.Value.ToString(),
                    User = user.Email,
                    Resource = dto.ResourcePath,
                    RiskScore = riskScore,
                    Decision = decision.ToString(),
                    Timestamp = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return decision;
        }

        public async Task<List<ActivityLogDTO>> GetUserLogsAsync(string userId)
        {
            return await _context.ActivityLogs
                .Include(l => l.User)
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.Timestamp)
                .Select(l => new ActivityLogDTO
                {
                    Id = l.Id,
                    UserEmail = l.User!.Email!,
                    IpAddress = l.IpAddress,
                    Country = l.Country,
                    ActivityType = l.ActivityType.ToString(),
                    Resource = l.Resource,
                    IsSuccessful = l.IsSuccessful,
                    Decision = l.Decision.ToString(),
                    RiskScore = l.RiskScore,
                    AnomalyReason = l.AnomalyReason,
                    Timestamp = l.Timestamp
                })
                .ToListAsync();
        }

        public async Task<List<ActivityLogDTO>> GetAllLogsAsync()
        {
            return await _context.ActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .Select(l => new ActivityLogDTO
                {
                    Id = l.Id,
                    UserEmail = l.User!.Email!,
                    IpAddress = l.IpAddress,
                    Country = l.Country,
                    ActivityType = l.ActivityType.ToString(),
                    Resource = l.Resource,
                    IsSuccessful = l.IsSuccessful,
                    Decision = l.Decision.ToString(),
                    RiskScore = l.RiskScore,
                    AnomalyReason = l.AnomalyReason,
                    Timestamp = l.Timestamp
                })
                .ToListAsync();
        }

        public async Task<List<AlertDTO>> GetAlertsAsync()
        {
            return await _context.SecurityAlerts
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AlertDTO
                {
                    Id = a.Id,
                    UserEmail = a.User!.Email!,
                    Level = a.Level.ToString(),
                    Status = a.Status.ToString(),
                    Description = a.Description,
                    ActionTaken = a.ActionTaken,
                    RiskScore = a.RiskScore,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task ResolveAlertAsync(int alertId)
        {
            var alert = await _context.SecurityAlerts.FindAsync(alertId);
            if (alert == null) return;

            alert.Status = AlertStatus.Resolved;
            alert.ResolvedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }
}