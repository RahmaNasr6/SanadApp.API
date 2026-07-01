using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Services;
using Sanad.Core.DTOs;
using Sanad.Shared;

namespace SanadApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideosController : ControllerBase
    {
        private readonly VideoService _videoService;

        public VideosController(VideoService videoService)
        {
            _videoService = videoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetVideos()
        {
            try
            {
                var videos = await _videoService.GetAllVideosAsync();

                if (videos == null || !videos.Any())
                {
                    return NotFound(new ApiResponse<List<VideoDto>>
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "لا توجد فيديوهات متاحة حالياً.",
                        Data = null
                    });
                }

                return Ok(new ApiResponse<List<VideoDto>>
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "تم استرجاع الفيديوهات بنجاح.",
                    Data = videos
                });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<List<VideoDto>>
                    {
                        StatusCode = StatusCodes.Status500InternalServerError,
                        Message = "حدث خطأ أثناء استرجاع البيانات.",
                        Data = null
                    });
            }
        }
    }
}

//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Sanad.BLL.Services;

//namespace SanadApp.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class VideosController : ControllerBase
//    {
//        private readonly VideoService _videoService;

//        public VideosController(VideoService videoService)
//        {
//            _videoService = videoService;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetVideos()
//        {
//            var videos = await _videoService.GetAllVideosAsync();
//            return Ok(videos);
//        }
//    }
//}
