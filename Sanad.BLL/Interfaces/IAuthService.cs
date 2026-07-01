using Sanad.Core.DTOs;


namespace Sanad.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto model);
        Task<AuthResponseDto> LoginAsync(LoginDto model);
        Task<bool> LogoutAsync(string token);
    }
}
