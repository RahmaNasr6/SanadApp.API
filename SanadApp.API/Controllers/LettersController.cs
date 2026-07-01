using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;

namespace Sanad_Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LettersController : ControllerBase
    {
        private readonly ILetterService _letterService;

        public LettersController(ILetterService letterService)
        {
            _letterService = letterService;
        }

        [HttpGet]
        public async Task<IActionResult> GetLetters(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _letterService.GetLettersAsync(pageNumber, pageSize);

                if (!result.Data.Any())
                {
                    return NotFound(new ApiResponse<object>
                    {
                        StatusCode = 404,
                        Message = "لا توجد حروف مسجلة حاليًا",
                        Data = null
                    });
                }

                return Ok(new ApiResponse<PagedResponse<LetterDto>>
                {
                    StatusCode = 200,
                    Message = "تم جلب الحروف بنجاح",
                    Data = result
                });
            }
            catch
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    StatusCode = 500,
                    Message = "حدث خطأ أثناء تنفيذ العملية",
                    Data = null
                });
            }
        }
    }


}
