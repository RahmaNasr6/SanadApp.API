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
    public class NumberService : INumberService
    {
        private readonly ApplicationDbContext _context;

        public NumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<NumberDto>> GetNumbersAsync(int pageNumber, int pageSize)
        {
            var query = _context.Numbers.AsQueryable();

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var numbers = await query
                .OrderBy(n => n.Value)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new NumberDto
                {
                    Id = n.Id,
                    Value = n.Value,
                    ImageUrl = n.ImageUrl
                })
                .ToListAsync();

            return new PagedResponse<NumberDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                Data = numbers
            };
        }
    }
}
