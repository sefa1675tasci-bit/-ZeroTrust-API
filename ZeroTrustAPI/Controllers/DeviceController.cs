using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.Enums;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DeviceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeviceController(AppDbContext context)
        {
            _context = context;
        }

        // Tüm cihazlar
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var devices = await _context.Devices.ToListAsync();
            return Ok(devices);
        }

        
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] Device device)
        {
            device.RegisteredAt = DateTime.Now;
            device.Status = DeviceStatus.Active;
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = "Cihaz basariyla kaydedildi.",
                Device = device
            });
        }

        
        [Authorize(Roles = "Admin,SecurityOfficer")]
        [HttpPost("{id}/isolate")]
        public async Task<IActionResult> Isolate(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null) return NotFound("Cihaz bulunamadi.");

            device.Status = DeviceStatus.Isolated;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"{device.Name} izole edildi.",
                Device = device
            });
        }

        
        [Authorize(Roles = "Admin,SecurityOfficer")]
        [HttpPost("{id}/block")]
        public async Task<IActionResult> Block(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null) return NotFound("Cihaz bulunamadi.");

            device.Status = DeviceStatus.Blocked;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"{device.Name} engellendi.",
                Device = device
            });
        }
    }
}