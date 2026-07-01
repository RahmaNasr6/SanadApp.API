using Sanad.Core.DTOs;
using Sanad.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface ILetterService
    {
        Task<PagedResponse<LetterDto>> GetLettersAsync(int pageNumber, int pageSize);
    }

}
