using Microsoft.EntityFrameworkCore;
using Sanad.Core.Entities;
using Sanad.DAL.Context;
using Sanad.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.DAL.Repository.Implementations
{
    public class PostRepository : IPostRepository
    {
        private readonly ApplicationDbContext _context;

        public PostRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Post post) =>
            _context.Posts.AddAsync(post).AsTask();

        public Task<List<Post>> GetAllWithUserAsync() =>
            _context.Posts
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

        public Task<Post?> GetByIdAsync(int id)
        {
            return _context.Posts
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Delete(Post post)
        {
            _context.Posts.Remove(post);
        }

        public Task SaveChangesAsync() =>
            _context.SaveChangesAsync();
    }
}
