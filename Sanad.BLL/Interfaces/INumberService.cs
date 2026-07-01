using Sanad.Core.DTOs;
using Sanad.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface INumberService
    {
        Task<PagedResponse<NumberDto>> GetNumbersAsync(int pageNumber, int pageSize);
    }
}
