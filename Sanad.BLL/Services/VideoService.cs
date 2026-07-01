using Sanad.Core.DTOs;
using Sanad.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Services
{
    public class VideoService
    {
        private readonly IVideoRepository _videoRepository;

        public VideoService(IVideoRepository videoRepository)
        {
            _videoRepository = videoRepository;
        }

        public async Task<List<VideoDto>> GetAllVideosAsync()
        {
            var videos = await _videoRepository.GetAllAsync();

            var result = videos.Select(v => new VideoDto
            {
                Id = v.Id,
                Title = v.Title,
                Video_Url = v.VideoUrl,
                Thumbnail_Url = v.ThumbnailUrl
            }).ToList();

            return result;
        }
    }
}
