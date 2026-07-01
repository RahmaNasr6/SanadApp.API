using Sanad.Core.DTOs;

namespace Sanad.BLL.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserProfileDto> GetProfileAsync(string userId);
        Task UpdateProfileAsync(string userId, UpdateUserProfileDto dto);
        Task UpdateProfileImageAsync(string userId, string imageUrl);

    }
}
