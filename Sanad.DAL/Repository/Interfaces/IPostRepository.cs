using Sanad.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.DAL.Repository.Interfaces
{
    public interface IPostRepository
    {
        Task AddAsync(Post post);

        Task<List<Post>> GetAllWithUserAsync();

        Task<Post?> GetByIdAsync(int id);

        void Delete(Post post);

        Task SaveChangesAsync();
    }
}
