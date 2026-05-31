using ZeroTrustAPI.DTOs;

namespace ZeroTrustAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto);
        Task<AuthResponseDTO?> LoginAsync(
            LoginDTO dto, string ipAddress, string deviceInfo);
    }
}