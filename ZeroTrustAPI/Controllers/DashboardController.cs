using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.Enums;

namespace ZeroTrustAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SecurityOfficer")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var totalUsers = await _context.Users.CountAsync();
            var activeUsers = await _context.Users
                .CountAsync(u => u.Status == UserStatus.Active);
            var suspendedUsers = await _context.Users
                .CountAsync(u => u.Status == UserStatus.Suspended);

            var totalDevices = await _context.Devices.CountAsync();
            var isolatedDevices = await _context.Devices
                .CountAsync(d => d.Status == DeviceStatus.Isolated);
            var blockedDevices = await _context.Devices
                .CountAsync(d => d.Status == DeviceStatus.Blocked);

            var openAlerts = await _context.SecurityAlerts
                .CountAsync(a => a.Status == AlertStatus.Open);
            var criticalAlerts = await _context.SecurityAlerts
                .CountAsync(a => a.Status == AlertStatus.Open &&
                                 a.Level == AlertLevel.Critical);

            var last24hLogs = await _context.ActivityLogs
                .CountAsync(l => l.Timestamp >= DateTime.Now.AddHours(-24));
            var last24hBlocked = await _context.ActivityLogs
                .CountAsync(l => l.Timestamp >= DateTime.Now.AddHours(-24) &&
                                 !l.IsSuccessful);

            var topRiskUsers = await _context.Users
                .OrderByDescending(u => u.RiskScore)
                .Take(5)
                .Select(u => new
                {
                    u.Email,
                    u.RiskScore,
                    Status = u.Status.ToString()
                })
                .ToListAsync();

            return Ok(new
            {
                Timestamp = DateTime.Now,

                SystemHealth = criticalAlerts == 0 ? "Normal" :
                               criticalAlerts < 3 ? "Dikkat" : "Kritik",

                Users = new
                {
                    Total = totalUsers,
                    Active = activeUsers,
                    Suspended = suspendedUsers
                },

                Devices = new
                {
                    Total = totalDevices,
                    Isolated = isolatedDevices,
                    Blocked = blockedDevices
                },

                Alerts = new
                {
                    Open = openAlerts,
                    Critical = criticalAlerts
                },

                Last24Hours = new
                {
                    TotalRequests = last24hLogs,
                    BlockedRequests = last24hBlocked,
                    BlockRate = last24hLogs > 0
                        ? $"{(double)last24hBlocked / last24hLogs * 100:F1}%"
                        : "0%"
                },

                TopRiskUsers = topRiskUsers
            });
        }

        
        [HttpGet("security-report")]
        public async Task<IActionResult> GetSecurityReport()
        {
            var alerts = await _context.SecurityAlerts
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .Take(50)
                .ToListAsync();

            var byLevel = alerts
                .GroupBy(a => a.Level)
                .Select(g => new
                {
                    Level = g.Key.ToString(),
                    Count = g.Count()
                });

            var byStatus = alerts
                .GroupBy(a => a.Status)
                .Select(g => new
                {
                    Status = g.Key.ToString(),
                    Count = g.Count()
                });

            return Ok(new
            {
                GeneratedAt = DateTime.Now,
                TotalAlerts = alerts.Count,
                ByLevel = byLevel,
                ByStatus = byStatus,
                RecentAlerts = alerts.Take(10).Select(a => new
                {
                    a.Id,
                    User = a.User?.Email,
                    Level = a.Level.ToString(),
                    a.Description,
                    a.RiskScore,
                    a.CreatedAt
                })
            });
        }
    }
}