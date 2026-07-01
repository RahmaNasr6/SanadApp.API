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
    public class VideoRepository : IVideoRepository
    {
        private readonly ApplicationDbContext _context;

        public VideoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Video>> GetAllAsync()
        {
            return await _context.Videos.ToListAsync();
        }
    }
}
