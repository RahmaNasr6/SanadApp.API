using Khazen.Domain.Entities.UsersModule;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Sanad.BLL.Interfaces;
using Sanad.Core.Constants;
using Sanad.Core.DTOs;
using Sanad.Core.Entities;
using Sanad.Core.Helpers;
using Sanad.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;

        public PostService(
            IPostRepository postRepo,
            IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager, INotificationService notificationService)
        {
            _postRepo = postRepo;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        public async Task<PostDto> CreateAsync(
                                    string userId,
                                    string token,
                                    CreatePostDto dto)
        {
            var post = new Post
            {
                Content = dto.Content,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _postRepo.AddAsync(post);

            await _postRepo.SaveChangesAsync();

            await _notificationService.SendPostNotificationAsync(
                "بوست جديد 📢",
                "تم نشر بوست جديد، اضغط للمشاهدة",
                post.Id.ToString());

            var user = await _userManager.FindByIdAsync(userId);

            var baseUrl = GetBaseUrl();
            var imageUrl = BuildFullImageUrl(baseUrl, user?.ProfileImageUrl);

            return new PostDto
            {
                Id = post.Id,
                UserId = userId,
                UserToken = token,
                Content = post.Content,
                UserName = user?.FullName ?? user?.UserName ?? "",
                ProfileImageUrl = imageUrl,
                CreatedAt = post.CreatedAt,
                CreatedAtText = TimeAgoHelper.ToArabicTimeAgo(post.CreatedAt)
            };
        }

        //public async Task<PostDto> CreateAsync(string userId, string token, CreatePostDto dto)
        //{
        //    var post = new Post
        //    {
        //        Content = dto.Content,
        //        UserId = userId,
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    await _postRepo.AddAsync(post);
        //    await _postRepo.SaveChangesAsync();

        //    var user = await _userManager.FindByIdAsync(userId);

        //    var baseUrl = GetBaseUrl();
        //    var imageUrl = BuildFullImageUrl(baseUrl, user?.ProfileImageUrl);

        //    return new PostDto
        //    {
        //        Id = post.Id,
        //        UserId = userId,
        //        UserToken = token,

        //        Content = post.Content,

        //        UserName = user?.FullName ?? user?.UserName ?? "",

        //        ProfileImageUrl = imageUrl,

        //        CreatedAt = post.CreatedAt,

        //        CreatedAtText = TimeAgoHelper.ToArabicTimeAgo(post.CreatedAt)
        //    };
        //}

        public async Task<List<PostDto>> GetAllAsync()
        {
            var posts = await _postRepo.GetAllWithUserAsync();

            var baseUrl = GetBaseUrl();

            return posts.Select(p =>
            {
                var imageUrl = BuildFullImageUrl(baseUrl, p.User.ProfileImageUrl);

                return new PostDto
                {
                    Id = p.Id,

                    UserId = p.UserId,

                    UserToken = "",

                    Content = p.Content,

                    UserName = p.User.FullName ?? p.User.UserName ?? "",

                    ProfileImageUrl = imageUrl,

                    CreatedAt = p.CreatedAt,

                    CreatedAtText = TimeAgoHelper.ToArabicTimeAgo(p.CreatedAt)
                };
            }).ToList();
        }

        public async Task<List<PostDto>> DeleteAsync(int postId)
        {
            var post = await _postRepo.GetByIdAsync(postId);

            if (post == null)
                throw new Exception("Post Not Found");

            _postRepo.Delete(post);

            await _postRepo.SaveChangesAsync();

            return await GetAllAsync();
        }

        private string GetBaseUrl()
        {
            var req = _httpContextAccessor.HttpContext?.Request;
            return req is null ? "" : $"{req.Scheme}://{req.Host}";
        }

        private static string BuildFullImageUrl(string baseUrl, string? storedPathOrUrl)
        {
            var path = string.IsNullOrWhiteSpace(storedPathOrUrl)
                ? AppConstants.DefaultUserImagePath
                : storedPathOrUrl.Trim();

            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                return path;

            if (string.IsNullOrWhiteSpace(baseUrl))
                return path;

            if (!path.StartsWith("/"))
                path = "/" + path;

            return baseUrl + path;
        }
    }
}

