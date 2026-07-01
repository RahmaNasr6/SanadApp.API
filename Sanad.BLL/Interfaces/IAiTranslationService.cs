using Microsoft.AspNetCore.Http;
using Sanad.Core.DTOs.Ai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface IAiTranslationService
    {
        Task<SignLanguageResponseDto> TranslateAsync(
            IFormFile video);
    }
}
