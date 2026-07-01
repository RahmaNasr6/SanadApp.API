using Microsoft.EntityFrameworkCore;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.DAL.Context;
using Sanad.Shared;


namespace Sanad.BLL.Services
{
    public class LetterService : ILetterService
    {
        private readonly ApplicationDbContext _context;

        public LetterService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<LetterDto>> GetLettersAsync(int pageNumber, int pageSize)
        {
            var query = _context.Letters.AsQueryable();

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var letters = await query
                .OrderBy(l => l.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LetterDto
                {
                    Id = l.Id,
                    Letter = l.LetterChar,
                    ImageUrl = l.ImageUrl
                })
                .ToListAsync();

            return new PagedResponse<LetterDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = letters
            };
        }
    }


}
