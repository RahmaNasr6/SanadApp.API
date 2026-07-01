using Microsoft.AspNetCore.Http;

namespace Sanad.Core.DTOs.Ai
{
    public class VideoUploadDto
    {
        public IFormFile Video { get; set; } = null!;
    }
}
