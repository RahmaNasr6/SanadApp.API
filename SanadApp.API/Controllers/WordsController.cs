using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;

namespace Sanad_Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WordsController : ControllerBase
    {
        private readonly IWordService _wordService;

        public WordsController(IWordService wordService)
        {
            _wordService = wordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetWords(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _wordService.GetWordsAsync(pageNumber, pageSize);

            if (!result.Data.Any())
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = 404,
                    Message = "لا توجد كلمات مسجلة حاليًا",
                    Data = null
                });
            }

            return Ok(new ApiResponse<PagedResponse<WordDto>>
            {
                StatusCode = 200,
                Message = "تم جلب الكلمات بنجاح",
                Data = result
            });
        }
    }

}
