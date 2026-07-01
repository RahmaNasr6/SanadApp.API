using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;

namespace Sanad_Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NumbersController : ControllerBase
    {
        private readonly INumberService _numberService;

        public NumbersController(INumberService numberService)
        {
            _numberService = numberService;
        }

        [HttpGet]
        public async Task<IActionResult> GetNumbers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _numberService.GetNumbersAsync(pageNumber, pageSize);

            if (!result.Data.Any())
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = 404,
                    Message = "لا توجد أرقام مسجلة حاليًا",
                    Data = null
                });
            }

            return Ok(new ApiResponse<PagedResponse<NumberDto>>
            {
                StatusCode = 200,
                Message = "تم جلب الأرقام بنجاح",
                Data = result
            });
        }
    }
}
