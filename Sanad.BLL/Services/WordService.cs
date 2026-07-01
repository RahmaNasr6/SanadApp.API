using Microsoft.EntityFrameworkCore;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.DAL.Context;
using Sanad.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Services
{
    public class WordService : IWordService
    {
        private readonly ApplicationDbContext _context;

        public WordService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<WordDto>> GetWordsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Words.AsQueryable();

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var words = await query
                .OrderBy(w => w.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(w => new WordDto
                {
                    Id = w.Id,
                    Word = w.WordText,
                    ImageUrl = w.ImageUrl
                })
                .ToListAsync();

            return new PagedResponse<WordDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = words
            };
        }
    }
}
