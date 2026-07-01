using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.DAL.Repository.Interfaces;

namespace Sanad.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllUsersAsync();

            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FullName,
                Role = u.Role
            }).ToList();
        }

        public async Task<UserProfileDto> GetProfileAsync(string userId)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            return new UserProfileDto
            {
                FullName = user.FullName,
                Email = user.Email!,
                //PhoneNumber = user.PhoneNumber!,
                //Age = user.Age,
                Role = user.Role,
                ProfileImageUrl = string.IsNullOrEmpty(user.ProfileImageUrl)
                    ? "/images/profile/default.jpg"
                    : user.ProfileImageUrl
            };
        }

        public async Task UpdateProfileAsync(string userId, UpdateUserProfileDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            user.FullName = dto.FullName;
            //user.PhoneNumber = dto.PhoneNumber;
            //user.Age = dto.Age;

            await _userRepo.UpdateAsync(user);
        }

        public async Task UpdateProfileImageAsync(string userId, string imageUrl)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            user.ProfileImageUrl = imageUrl;
            await _userRepo.UpdateAsync(user);
        }


    }



}
