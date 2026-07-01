using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;

namespace SanadApp.API.Controllers
{
    [ApiController]
    [Route("api/speech")]
    public class SpeechController : ControllerBase
    {
        private readonly ISpeechService _speechService;

        public SpeechController(ISpeechService speechService)
        {
            _speechService = speechService;
        }

        [HttpPost("transcribe")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Transcribe([FromForm] SpeechRequestDto request)
        {
            // 1️⃣ لا يوجد ملف
            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    StatusCode = 400,
                    Message = "لم يتم إرسال ملف صوتي",
                    Data = null
                });
            }

            try
            {
                using var stream = request.File.OpenReadStream();
                var text = _speechService.RecognizeSpeechFromStream(
                    stream,
                    request.File.FileName
                );

                // 2️⃣ الصوت لا يحتوي على كلام
                if (string.IsNullOrWhiteSpace(text))
                {
                    return StatusCode(422, new ApiResponse<string>
                    {
                        StatusCode = 422,
                        Message = "لم يتم التعرف على أي كلام من الصوت",
                        Data = null
                    });
                }

                // 3️⃣ نجاح
                return Ok(new ApiResponse<string>
                {
                    StatusCode = 200,
                    Message = "تم تحويل الصوت إلى نص بنجاح",
                    Data = text
                });
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(new ApiResponse<string>
                {
                    StatusCode = 400,
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Grpc.Core.RpcException)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    StatusCode = 500,
                    Message = "حدث خطأ أثناء الاتصال بخدمة Google Speech",
                    Data = null
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    StatusCode = 500,
                    Message = "حدث خطأ غير متوقع في السيرفر",
                    Data = null
                });
            }
        }
    }
}
