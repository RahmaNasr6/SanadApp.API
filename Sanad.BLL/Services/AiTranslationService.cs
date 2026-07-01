using Microsoft.AspNetCore.Http;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs.Ai;
using System.Net.Http.Json;

namespace Sanad.BLL.Services
{
    public class AiTranslationService : IAiTranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly VideoMetadataService _metadataService;
        private readonly VideoProcessingService _videoProcessingService;

        public AiTranslationService(
            HttpClient httpClient,
            VideoMetadataService metadataService,
            VideoProcessingService videoProcessingService)
        {
            _httpClient = httpClient;
            _metadataService = metadataService;
            _videoProcessingService = videoProcessingService;
        }

        public async Task<SignLanguageResponseDto> TranslateAsync(IFormFile video)
        {
            if (video == null || video.Length == 0)
            {
                throw new Exception("يرجى اختيار فيديو");
            }

            var allowedExtensions = new[] { ".mp4", ".mov" };

            string extension =
                Path.GetExtension(video.FileName)
                    .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new Exception(
                    "صيغة الفيديو غير مدعومة، يُسمح فقط بملفات MP4 و MOV");
            }

            long maxSize = 50 * 1024 * 1024;

            if (video.Length > maxSize)
            {
                throw new Exception(
                    "حجم الفيديو كبير جداً، الحد الأقصى 50 ميجابايت");
            }

            string uploadsFolder =
                Path.Combine(
                    Path.GetTempPath(),
                    "SanadAi");

            Directory.CreateDirectory(uploadsFolder);

            string originalFilePath =
                Path.Combine(
                    uploadsFolder,
                    $"{Guid.NewGuid()}{extension}");

            await using (var stream =
                new FileStream(
                    originalFilePath,
                    FileMode.Create))
            {
                await video.CopyToAsync(stream);
            }

            string finalPath = originalFilePath;

            try
            {
                // =============================
                // Read Metadata
                // =============================

                var metadata =
                    await _metadataService
                        .GetVideoMetadataAsync(
                            originalFilePath);

                // =============================
                // Validate Duration
                // =============================

                const double maxDuration = 10.0;
                const double tolerance = 0.2;

                

                if (metadata.DurationSeconds > maxDuration + tolerance)
                {
                    throw new Exception(
                        $"مدة الفيديو يجب ألا تتجاوز {maxDuration} ثوانٍ، مدة الفيديو الحالية {metadata.DurationSeconds:F2} ثانية");
                }

                // =============================
                // MOV -> MP4
                // =============================

                if (extension == ".mov")
                {
                    finalPath =
                        await _videoProcessingService
                            .ConvertMovToMp4Async(
                                finalPath);

                    metadata =
                        await _metadataService
                            .GetVideoMetadataAsync(
                                finalPath);
                }

                // =============================
                // FPS -> 30
                // =============================

                if (Math.Abs(metadata.Fps - 30) > 0.5)
                {
                    finalPath =
                        await _videoProcessingService
                            .ConvertTo30FpsAsync(
                                finalPath);

                    metadata =
                        await _metadataService
                            .GetVideoMetadataAsync(
                                finalPath);

                    if (Math.Abs(metadata.Fps - 30) > 1)
                    {
                        throw new Exception(
                            $"تعذر ضبط عدد الإطارات إلى 30 إطار/ثانية، القيمة الحالية {metadata.Fps:F2}");
                    }
                }

                // =============================
                // Send To AI Model
                // =============================

                using var form =
                    new MultipartFormDataContent();

                await using var fileStream =
                    File.OpenRead(finalPath);

                form.Add(
                    new StreamContent(fileStream),
                    "video",
                    Path.GetFileName(finalPath));

                var response =
                    await _httpClient.PostAsync(
                        "predict",
                        form);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent =
                        await response.Content
                            .ReadAsStringAsync();

                    throw new Exception(
                        $"فشل الاتصال بنموذج الذكاء الاصطناعى. Status Code: {(int)response.StatusCode} - Response: {errorContent}");
                }

                var result =
                    await response.Content
                        .ReadFromJsonAsync<SignLanguageResponseDto>();

                if (result == null)
                {
                    throw new Exception(
                        "لم يتم استلام نتيجة من نموذج الذكاء الاصطناعى");
                }

                

                return result;
            }
            finally
            {
                try
                {
                    if (File.Exists(originalFilePath))
                    {
                        File.Delete(originalFilePath);
                    }

                    if (finalPath != originalFilePath &&
                        File.Exists(finalPath))
                    {
                        File.Delete(finalPath);
                    }
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }
}
//using Microsoft.AspNetCore.Http;
//using Sanad.BLL.Interfaces;
//using Sanad.Core.DTOs.Ai;
//using System.Net.Http.Json;

//namespace Sanad.BLL.Services
//{
//    public class AiTranslationService : IAiTranslationService
//    {
//        private readonly HttpClient _httpClient;
//        private readonly VideoMetadataService _metadataService;
//        private readonly VideoProcessingService _videoProcessingService;

//        public AiTranslationService(
//            HttpClient httpClient,
//            VideoMetadataService metadataService,
//            VideoProcessingService videoProcessingService)
//        {
//            _httpClient = httpClient;
//            _metadataService = metadataService;
//            _videoProcessingService = videoProcessingService;
//        }

//        public async Task<SignLanguageResponseDto> TranslateAsync(IFormFile video)
//        {
//            if (video == null || video.Length == 0)
//            {
//                throw new Exception("يرجى اختيار فيديو");
//            }

//            var allowedExtensions = new[] { ".mp4", ".mov" };

//            string extension =
//                Path.GetExtension(video.FileName)
//                    .ToLowerInvariant();

//            if (!allowedExtensions.Contains(extension))
//            {
//                throw new Exception(
//                    "صيغة الفيديو غير مدعومة، يُسمح فقط بملفات MP4 و MOV");
//            }

//            long maxSize = 50 * 1024 * 1024;

//            if (video.Length > maxSize)
//            {
//                throw new Exception(
//                    "حجم الفيديو كبير جداً، الحد الأقصى 50 ميجابايت");
//            }

//            string uploadsFolder =
//                Path.Combine(
//                    Path.GetTempPath(),
//                    "SanadAi");

//            Directory.CreateDirectory(uploadsFolder);

//            string originalFilePath =
//                Path.Combine(
//                    uploadsFolder,
//                    $"{Guid.NewGuid()}{extension}");

//            await using (var stream =
//                new FileStream(
//                    originalFilePath,
//                    FileMode.Create))
//            {
//                await video.CopyToAsync(stream);
//            }

//            string finalPath = originalFilePath;

//            try
//            {
//                // =============================
//                // Read Metadata
//                // =============================

//                var metadata =
//                    await _metadataService
//                        .GetVideoMetadataAsync(
//                            originalFilePath);

//                // =============================
//                // Validate Duration
//                // =============================

//                //if (metadata.DurationSeconds > 6)
//                //{
//                //    throw new Exception(
//                //        $"Video duration must not exceed 6 seconds. Current duration = {metadata.DurationSeconds:F2}s");
//                //}
//                const double maxDuration = 10.0;
//                const double tolerance = 0.2;

//                // Debug مؤقت
//                Console.WriteLine(
//                    $"Duration = {metadata.DurationSeconds}");

//                if (metadata.DurationSeconds > maxDuration + tolerance)
//                {
//                    throw new Exception(
//                        $"مدة الفيديو يجب ألا تتجاوز {maxDuration} ثوانٍ، مدة الفيديو الحالية {metadata.DurationSeconds:F2} ثانية");
//                }

//                // =============================
//                // MOV -> MP4
//                // =============================

//                if (extension == ".mov")
//                {
//                    finalPath =
//                        await _videoProcessingService
//                            .ConvertMovToMp4Async(
//                                finalPath);

//                    // Re-read metadata after conversion
//                    metadata =
//                        await _metadataService
//                            .GetVideoMetadataAsync(
//                                finalPath);
//                }

//                // =============================
//                // FPS -> 30
//                // =============================

//                if (Math.Abs(metadata.Fps - 30) > 0.5)
//                {
//                    finalPath =
//                        await _videoProcessingService
//                            .ConvertTo30FpsAsync(
//                                finalPath);

//                    // Re-read metadata after FPS conversion
//                    metadata =
//                        await _metadataService
//                            .GetVideoMetadataAsync(
//                                finalPath);

//                    // Verify conversion succeeded
//                    if (Math.Abs(metadata.Fps - 30) > 1)
//                    {
//                        throw new Exception(
//                            $"تعذر ضبط عدد الإطارات إلى 30 إطار/ثانية، القيمة الحالية {metadata.Fps:F2}");
//                    }
//                }

//                // =============================
//                // Send To AI Model
//                // =============================

//                using var form =
//                    new MultipartFormDataContent();

//                await using var fileStream =
//                    File.OpenRead(finalPath);

//                form.Add(
//                    new StreamContent(fileStream),
//                    "video",
//                    Path.GetFileName(finalPath));

//                var response =
//                    await _httpClient.PostAsync(
//                        "predict",
//                        form);

//                response.EnsureSuccessStatusCode();

//                var result =
//                    await response.Content
//                        .ReadFromJsonAsync<SignLanguageResponseDto>();

//                if (result == null)
//                {
//                    throw new Exception(
//                        "لم يتم استلام نتيجة من نموذج الذكاء الاصطناعى");
//                }

//                return result;
//            }
//            finally
//            {
//                try
//                {
//                    if (File.Exists(originalFilePath))
//                    {
//                        File.Delete(originalFilePath);
//                    }

//                    if (finalPath != originalFilePath &&
//                        File.Exists(finalPath))
//                    {
//                        File.Delete(finalPath);
//                    }
//                }
//                catch
//                {
//                    // Ignore cleanup errors
//                }
//            }
//        }
//    }
//}