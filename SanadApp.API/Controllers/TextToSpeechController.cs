using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Shared;

namespace SanadApp.API.Controllers
{
    [ApiController]
    [Route("api/text-to-speech")]
    public class TextToSpeechController : ControllerBase
    {
        private readonly ITextToSpeechService _service;

        public TextToSpeechController(ITextToSpeechService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Convert([FromBody] string text)
        {
            var result = await _service.ConvertAsync(text);

            if (!result.success)
                return BadRequest(new ApiResponse<string>
                {
                    StatusCode = 400,
                    Message = result.message
                });

            return Ok(new ApiResponse<string>
            {
                StatusCode = 200,
                Message = result.message,
                Data = result.audioUrl
            });
        }
    }

}
