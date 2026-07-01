using Khazen.Domain.Entities.UsersModule;

namespace Sanad.DAL.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser?> GetByIdAsync(string id);
        Task UpdateAsync(ApplicationUser user);
    }
}
