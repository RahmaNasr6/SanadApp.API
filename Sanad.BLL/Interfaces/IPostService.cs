using Sanad.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface IPostService
    {
        Task<PostDto> CreateAsync(string userId, string token, CreatePostDto dto);

        Task<List<PostDto>> GetAllAsync();

        Task<List<PostDto>> DeleteAsync(int postId);
    }
}
