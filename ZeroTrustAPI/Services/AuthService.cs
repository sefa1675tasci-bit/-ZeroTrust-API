using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ZeroTrustAPI.Data;
using ZeroTrustAPI.DTOs;
using ZeroTrustAPI.Enums;
using ZeroTrustAPI.Models;

namespace ZeroTrustAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AuthService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _context = context;
        }

        public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null) return null;

            var user = new AppUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                Department = dto.Department
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) return null;

            if (!await _roleManager.RoleExistsAsync(dto.Role))
                await _roleManager.CreateAsync(new IdentityRole(dto.Role));

            await _userManager.AddToRoleAsync(user, dto.Role);

            // Davranış profili oluştur
            var profile = new BehaviorProfile
            {
                UserId = user.Id,
                TypicalCountry = "Turkey",
                TypicalLoginHourStart = 8,
                TypicalLoginHourEnd = 18
            };

            _context.BehaviorProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return await GenerateTokenAsync(user);
        }

        public async Task<AuthResponseDTO?> LoginAsync(
            LoginDTO dto, string ipAddress, string deviceInfo)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return null;

            var isPasswordValid = await _userManager
                .CheckPasswordAsync(user, dto.Password);

            if (!isPasswordValid)
            {
                user.FailedLoginCount++;
                user.RiskScore += 10;

                var failLog = new ActivityLog
                {
                    UserId = user.Id,
                    IpAddress = ipAddress,
                    Country = "Turkey",
                    ActivityType = ActivityType.Login,
                    Resource = "/auth/login",
                    IsSuccessful = false,
                    Decision = AccessDecision.Denied,
                    RiskScore = 10,
                    AnomalyReason = "Yanlis sifre",
                    Timestamp = DateTime.Now
                };

                _context.ActivityLogs.Add(failLog);
                await _context.SaveChangesAsync();
                await _userManager.UpdateAsync(user);
                return null;
            }

            user.LastLoginAt = DateTime.Now;
            user.LastLoginIp = ipAddress;
            user.FailedLoginCount = 0;
            await _userManager.UpdateAsync(user);

            var log = new ActivityLog
            {
                UserId = user.Id,
                IpAddress = ipAddress,
                Country = "Turkey",
                ActivityType = ActivityType.Login,
                Resource = "/auth/login",
                IsSuccessful = true,
                Decision = AccessDecision.Allowed,
                RiskScore = 0,
                Timestamp = DateTime.Now
            };

            _context.ActivityLogs.Add(log);
            await _context.SaveChangesAsync();

            return await GenerateTokenAsync(user);
        }

        private async Task<AuthResponseDTO> GenerateTokenAsync(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName),
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var expiry = DateTime.Now.AddHours(8);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: credentials
            );

            return new AuthResponseDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                FullName = user.FullName,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "Bilinmiyor",
                RiskScore = user.RiskScore,
                AccessDecision = "Allowed",
                ExpiresAt = expiry
            };
        }
    }
}