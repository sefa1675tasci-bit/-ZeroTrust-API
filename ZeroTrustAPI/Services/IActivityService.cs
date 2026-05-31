using ZeroTrustAPI.DTOs;
using ZeroTrustAPI.Enums;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Services
{
    public interface IActivityService
    {
        Task<AccessDecision> RequestAccessAsync(
            string userId, string ipAddress, ResourceAccessDTO dto);
        Task<List<ActivityLogDTO>> GetUserLogsAsync(string userId);
        Task<List<ActivityLogDTO>> GetAllLogsAsync();
        Task<List<AlertDTO>> GetAlertsAsync();
        Task ResolveAlertAsync(int alertId);
    }
}