using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZeroTrustAPI.DTOs;
using ZeroTrustAPI.Services;

namespace ZeroTrustAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ActivityController : ControllerBase
    {
        private readonly IActivityService _activityService;

        public ActivityController(IActivityService activityService)
        {
            _activityService = activityService;
        }

        
        [HttpPost("access")]
        public async Task<IActionResult> RequestAccess(
            [FromBody] ResourceAccessDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown";

            var decision = await _activityService
                .RequestAccessAsync(userId, ipAddress, dto);

            return Ok(new
            {
                Decision = decision.ToString(),
                Resource = dto.ResourcePath,
                Timestamp = DateTime.Now
            });
        }

        
        [HttpGet("my-logs")]
        public async Task<IActionResult> GetMyLogs()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var logs = await _activityService.GetUserLogsAsync(userId);
            return Ok(logs);
        }

        
        [Authorize(Roles = "Admin,SecurityOfficer")]
        [HttpGet("all-logs")]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _activityService.GetAllLogsAsync();
            return Ok(logs);
        }

        
        [Authorize(Roles = "Admin,SecurityOfficer")]
        [HttpGet("alerts")]
        public async Task<IActionResult> GetAlerts()
        {
            var alerts = await _activityService.GetAlertsAsync();
            return Ok(alerts);
        }

        
        [Authorize(Roles = "Admin,SecurityOfficer")]
        [HttpPost("alerts/{id}/resolve")]
        public async Task<IActionResult> ResolveAlert(int id)
        {
            await _activityService.ResolveAlertAsync(id);
            return Ok(new { Message = $"Alarm {id} cozuldu." });
        }
    }
}