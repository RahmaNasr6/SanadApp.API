using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs.Ai;
using Sanad.Shared;

namespace SanadApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController : ControllerBase
    {
        private readonly IAiTranslationService _aiTranslationService;

        public AiController(
            IAiTranslationService aiTranslationService)
        {
            _aiTranslationService = aiTranslationService;
        }

        [Authorize]
        [HttpPost("translate")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<SignLanguageResponseDto>>>
      Translate([FromForm] VideoUploadDto request)
        {
            try
            {
                var result =
                    await _aiTranslationService
                        .TranslateAsync(request.Video);

                return Ok(
                    ApiResponse<SignLanguageResponseDto>
                        .Success(
                            result,
                            "تم تحليل الفيديو بنجاح"));
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    StackTrace = ex.ToString()
                });
            }
            //catch (Exception ex)
            //{
            //    return BadRequest(
            //        ApiResponse<SignLanguageResponseDto>
            //            .BadRequest(ex.Message));
            //}
        }

        [HttpGet("ffmpeg-test")]
        public IActionResult FfmpegTest()
        {
            string ffmpegPath =
                Path.Combine(
                    AppContext.BaseDirectory,
                    "ffmpeg_Ai",
                    "ffmpeg.exe");

            string ffprobePath =
                Path.Combine(
                    AppContext.BaseDirectory,
                    "ffmpeg_Ai",
                    "ffprobe.exe");

            return Ok(new
            {
                BaseDirectory = AppContext.BaseDirectory,

                FfmpegPath = ffmpegPath,
                FfmpegExists = System.IO.File.Exists(ffmpegPath),

                FfprobePath = ffprobePath,
                FfprobeExists = System.IO.File.Exists(ffprobePath)
            });
        }
    }

}