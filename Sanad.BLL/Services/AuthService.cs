using Khazen.Application.Common.Interfaces.Authentication;
using Khazen.Domain.Entities.UsersModule;
using Microsoft.AspNetCore.Identity;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;

namespace Sanad.BLL.Services
{
    public class AuthService(UserManager<ApplicationUser> userManager, IJwtTokenGenerator jwtTokenGenerator) : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
        //private readonly ApplicationDbContext _context;

        public async Task<AuthResponseDto> LoginAsync(LoginDto model)
        {
            var user = await _userManager.FindByNameAsync(model.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return new AuthResponseDto { IsAuthenticated = false, Message = "بيانات الدخول غير صحيحة" };

            var userRoles = await _userManager.GetRolesAsync(user);

            var token = await _jwtTokenGenerator.CreateJWTTokenAsync(user);
            return new AuthResponseDto
            {
                IsAuthenticated = true,
                Token = token,
                Expiration = DateTime.UtcNow.AddYears(1),
                Role = userRoles.FirstOrDefault() ?? "User",
                Message = "تم تسجيل الدخول بنجاح"
            };
        }

        public Task<bool> LogoutAsync(string token)
        {
            return Task.FromResult(true);
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto model)
        {
            var user = await _userManager.FindByNameAsync(model.Email);
            if (user is not null)
                return new AuthResponseDto { IsAuthenticated = false, Message = "the Email already in use" };

            var newUser = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email,
                Role = model.Role
            };

            var result = await _userManager.CreateAsync(newUser, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { IsAuthenticated = false, Message = errors };
            }

            await _userManager.AddToRoleAsync(newUser, model.Role);

            var token = await _jwtTokenGenerator.CreateJWTTokenAsync(newUser);

            return new AuthResponseDto
            {
                IsAuthenticated = true,
                Token = token,
                Message = "تم التسجيل بنجاح",
                Role = model.Role
            };
        }
    }
}
