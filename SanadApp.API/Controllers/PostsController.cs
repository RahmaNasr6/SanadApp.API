using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;
using System.Security.Claims;

namespace SanadApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePostDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Content))
            {
                return BadRequest(new ApiResponse<object>
                {
                    StatusCode = 400,
                    Message = "المحتوى لا يمكن أن يكون فارغاً",
                    Data = null
                });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<object>
                {
                    StatusCode = 401,
                    Message = "التوكين غير صالح",
                    Data = null
                });
            }

            try
            {
                var token = Request.Headers["Authorization"]
                                    .ToString()
                                    .Replace("Bearer ", "");

                var postDto = await _postService.CreateAsync(
                    userId,
                    token,
                    dto);

                return Ok(new ApiResponse<object>
                {
                    StatusCode = 200,
                    Message = "تمت كتابة المحتوى بنجاح",
                    Data = postDto,
                    IsSuccess = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    StatusCode = 500,
                    Message = "حدث خطأ أثناء إنشاء البوست",
                    Data = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var posts = await _postService.GetAllAsync();

                return Ok(new ApiResponse<object>
                {
                    StatusCode = 200,
                    Message = "تم جلب البوستات بنجاح",
                    Data = posts,
                    IsSuccess = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    StatusCode = 500,
                    Message = "حدث خطأ أثناء جلب البوستات",
                    Data = ex.Message
                });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(
              [FromBody] DeletePostDto dto)
        {
            try
            {
                var posts = await _postService.DeleteAsync(dto.Id);

                return Ok(new ApiResponse<object>
                {
                    StatusCode = 200,
                    Message = "تم حذف البوست بنجاح",
                    Data = posts,
                    IsSuccess = true
                });
            }
            catch (Exception ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = 404,
                    Message = ex.Message,
                    Data = null
                });
            }
        }
    }
}
