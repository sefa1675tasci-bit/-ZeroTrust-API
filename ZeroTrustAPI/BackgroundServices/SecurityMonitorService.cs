using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Algorithms;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.Enums;
using ZeroTrustAPI.Hubs;

namespace ZeroTrustAPI.BackgroundServices
{
    public class SecurityMonitorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<SecurityHub> _hubContext;
        private readonly ILogger<SecurityMonitorService> _logger;

        public SecurityMonitorService(
            IServiceProvider serviceProvider,
            IHubContext<SecurityHub> hubContext,
            ILogger<SecurityMonitorService> logger)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Guvenlik Monitoru basladi.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await MonitorAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Guvenlik monitoru hatasi.");
                }

                await Task.Delay(10000, stoppingToken); 
            }
        }

        private async Task MonitorAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var anomalyAlgorithm = scope.ServiceProvider
                .GetRequiredService<AnomalyDetectionAlgorithm>();

            
            var activeUsers = await context.Users
                .Where(u => u.Status == UserStatus.Active &&
                            u.LastLoginAt >= DateTime.Now.AddHours(-8))
                .ToListAsync();

            foreach (var user in activeUsers)
            {
                
                var anomaly = await anomalyAlgorithm
                    .DetectAsync(user, user.LastLoginIp ?? "");

                if (anomaly.IsAnomaly && anomaly.TotalRiskPoints > 60)
                {
                    _logger.LogWarning(
                        $"Anomali tespit edildi: {user.Email} " +
                        $"Risk: {anomaly.TotalRiskPoints}");

                    
                    if (anomaly.TotalRiskPoints > 80)
                    {
                        user.Status = UserStatus.Suspended;
                        await context.SaveChangesAsync();

                        _logger.LogWarning(
                            $"Kullanici askiya alindi: {user.Email}");
                    }

                   
                    await _hubContext.Clients.All.SendAsync("SecurityAlert", new
                    {
                        Type = "AnomalyDetected",
                        User = user.Email,
                        RiskScore = anomaly.TotalRiskPoints,
                        Anomalies = anomaly.Anomalies
                            .Select(a => a.Description),
                        Timestamp = DateTime.Now
                    });
                }

                
                await anomalyAlgorithm.UpdateBehaviorProfileAsync(user);
            }

            
            var openAlerts = await context.SecurityAlerts
                .CountAsync(a => a.Status == AlertStatus.Open);

            var criticalAlerts = await context.SecurityAlerts
                .CountAsync(a => a.Status == AlertStatus.Open &&
                                 a.Level == AlertLevel.Critical);

           
            await _hubContext.Clients.All.SendAsync("SystemStatus", new
            {
                Timestamp = DateTime.Now,
                ActiveUsers = activeUsers.Count,
                OpenAlerts = openAlerts,
                CriticalAlerts = criticalAlerts,
                SystemHealth = criticalAlerts == 0 ? "Normal" :
                               criticalAlerts < 3 ? "Dikkat" : "Kritik"
            });
        }
    }
}