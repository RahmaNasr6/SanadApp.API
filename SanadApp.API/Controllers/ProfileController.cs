using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;
using System.Security.Claims;


namespace SanadApp.API.Controllers
{
    [ApiController]
    [Route("api/profile")]
    public class ProfileController : ControllerBase
    {
        private readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
        [Authorize] //(Roles = "Admin")
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _userService.GetProfileAsync(userId);

            return Ok(new ApiResponse<UserProfileDto>
            {
                StatusCode = 200,
                Message = "تم جلب بيانات الملف الشخصي",
                Data = profile
            });
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
        {
            try
            {
                var userId = GetUserId();

                // 1️⃣ جلب المستخدم الحالي
                var currentProfile = await _userService.GetProfileAsync(userId);

                // 2️⃣ تحديث الحقول الأساسية فقط لو موجودة
                currentProfile.FullName = string.IsNullOrEmpty(dto.FullName) ? currentProfile.FullName : dto.FullName;
                currentProfile.Email = string.IsNullOrEmpty(dto.Email) ? currentProfile.Email : dto.Email;
                currentProfile.Role = string.IsNullOrEmpty(dto.Role) ? currentProfile.Role : dto.Role;

                await _userService.UpdateProfileAsync(userId, new UpdateUserProfileDto
                {
                    FullName = currentProfile.FullName,
                    Email = currentProfile.Email,
                    Role = currentProfile.Role
                });

                // 3️⃣ تحديث الصورة لو موجودة
                if (dto.ProfileImage != null && dto.ProfileImage.Length > 0)
                {
                    var allowed = new[] { ".jpg", ".jpeg", ".png" };
                    var ext = Path.GetExtension(dto.ProfileImage.FileName).ToLower();

                    if (!allowed.Contains(ext))
                    {
                        return StatusCode(400, new
                        {
                            statusCode = 400,
                            message = "نوع الصورة غير مدعوم",
                            data = currentProfile
                        });
                    }

                    // حذف الصورة القديمة
                    if (!string.IsNullOrEmpty(currentProfile.ProfileImageUrl) &&
                        !currentProfile.ProfileImageUrl.Contains("default.jpg"))
                    {
                        var oldImagePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            currentProfile.ProfileImageUrl.TrimStart('/').Replace("/", "\\")
                        );

                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    // رفع الصورة الجديدة
                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profile");
                    Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await dto.ProfileImage.CopyToAsync(stream);

                    var imageUrl = $"/images/profile/{fileName}";
                    await _userService.UpdateProfileImageAsync(userId, imageUrl);

                    currentProfile.ProfileImageUrl = imageUrl;
                }

                // 4️⃣ إرجاع الداتا بعد التعديل مع StatusCode
                return StatusCode(200, new
                {
                    statusCode = 200,
                    message = "تم تحديث الملف الشخصي بنجاح ",
                    data = new
                    {
                        fullName = currentProfile.FullName,
                        email = currentProfile.Email,
                        role = currentProfile.Role,
                        profileImageUrl = currentProfile.ProfileImageUrl
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = $"حدث خطأ أثناء تحديث الملف الشخصي: {ex.Message} ",
                    data = dto
                });
            }
        }

        //[Authorize]
        //[HttpPut]
        //public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
        //{
        //    try
        //    {
        //        var userId = GetUserId();

        //        // 1️⃣ جلب المستخدم الحالي
        //        var currentProfile = await _userService.GetProfileAsync(userId);

        //        // 2️⃣ تحديث الحقول الأساسية فقط لو موجودة
        //        currentProfile.FullName = string.IsNullOrEmpty(dto.FullName) ? currentProfile.FullName : dto.FullName;
        //        currentProfile.Email = string.IsNullOrEmpty(dto.Email) ? currentProfile.Email : dto.Email;
        //        currentProfile.Role = string.IsNullOrEmpty(dto.Role) ? currentProfile.Role : dto.Role;

        //        await _userService.UpdateProfileAsync(userId, new UpdateUserProfileDto
        //        {
        //            FullName = currentProfile.FullName,
        //            Email = currentProfile.Email,
        //            Role = currentProfile.Role
        //        });

        //        // 3️⃣ تحديث الصورة لو موجودة
        //        if (dto.ProfileImage != null && dto.ProfileImage.Length > 0)
        //        {
        //            var allowed = new[] { ".jpg", ".jpeg", ".png" };
        //            var ext = Path.GetExtension(dto.ProfileImage.FileName).ToLower();

        //            if (!allowed.Contains(ext))
        //            {
        //                return BadRequest(new
        //                {
        //                    message = "نوع الصورة غير مدعوم",
        //                    data = currentProfile
        //                });
        //            }

        //            // حذف الصورة القديمة
        //            if (!string.IsNullOrEmpty(currentProfile.ProfileImageUrl) &&
        //                !currentProfile.ProfileImageUrl.Contains("default.png"))
        //            {
        //                var oldImagePath = Path.Combine(
        //                    Directory.GetCurrentDirectory(),
        //                    "wwwroot",
        //                    currentProfile.ProfileImageUrl.TrimStart('/').Replace("/", "\\")
        //                );

        //                if (System.IO.File.Exists(oldImagePath))
        //                    System.IO.File.Delete(oldImagePath);
        //            }

        //            // رفع الصورة الجديدة
        //            var fileName = $"{Guid.NewGuid()}{ext}";
        //            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profile");
        //            Directory.CreateDirectory(folderPath);

        //            var filePath = Path.Combine(folderPath, fileName);
        //            using var stream = new FileStream(filePath, FileMode.Create);
        //            await dto.ProfileImage.CopyToAsync(stream);

        //            var imageUrl = $"/images/profile/{fileName}";
        //            await _userService.UpdateProfileImageAsync(userId, imageUrl);

        //            currentProfile.ProfileImageUrl = imageUrl;
        //        }

        //        // 4️⃣ إرجاع الداتا بعد التعديل
        //        return Ok(new
        //        {
        //            message = "تم تحديث الملف الشخصي بنجاح ",
        //            data = new
        //            {
        //                fullName = currentProfile.FullName,
        //                email = currentProfile.Email,
        //                role = currentProfile.Role,
        //                profileImageUrl = currentProfile.ProfileImageUrl
        //            }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            message = $"حدث خطأ أثناء تحديث الملف الشخصي: {ex.Message}",
        //            data = dto
        //        });
        //    }
        //}

        //[Authorize]
        //[HttpPut]
        //public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
        //{
        //    try
        //    {
        //        var userId = GetUserId();

        //        // 1️⃣ تحديث البيانات الأساسية
        //        await _userService.UpdateProfileAsync(userId, dto);

        //        // 2️⃣ تحديث الصورة لو موجودة
        //        if (dto.ProfileImage != null && dto.ProfileImage.Length > 0)
        //        {
        //            var allowed = new[] { ".jpg", ".jpeg", ".png" };
        //            var ext = Path.GetExtension(dto.ProfileImage.FileName).ToLower();

        //            if (!allowed.Contains(ext))
        //            {
        //                return BadRequest(new ApiResponse<object>
        //                {
        //                    StatusCode = 400,
        //                    Message = "نوع الصورة غير مدعوم",
        //                    Data = null
        //                });
        //            }

        //            // نجيب البروفايل الحالي
        //            var currentProfile = await _userService.GetProfileAsync(userId);

        //            // نحذف الصورة القديمة
        //            if (!string.IsNullOrEmpty(currentProfile.ProfileImageUrl) &&
        //                !currentProfile.ProfileImageUrl.Contains("default.png"))
        //            {
        //                var oldImagePath = Path.Combine(
        //                    Directory.GetCurrentDirectory(),
        //                    "wwwroot",
        //                    currentProfile.ProfileImageUrl.TrimStart('/').Replace("/", "\\")
        //                );

        //                if (System.IO.File.Exists(oldImagePath))
        //                    System.IO.File.Delete(oldImagePath);
        //            }

        //            // نرفع الصورة الجديدة
        //            var fileName = $"{Guid.NewGuid()}{ext}";
        //            var folderPath = Path.Combine(
        //                Directory.GetCurrentDirectory(),
        //                "wwwroot/images/profile"
        //            );

        //            Directory.CreateDirectory(folderPath);

        //            var filePath = Path.Combine(folderPath, fileName);
        //            using var stream = new FileStream(filePath, FileMode.Create);
        //            await dto.ProfileImage.CopyToAsync(stream);

        //            var imageUrl = $"/images/profile/{fileName}";
        //            await _userService.UpdateProfileImageAsync(userId, imageUrl);
        //        }

        //        // 3️⃣ نرجّع الداتا بعد التعديل
        //        var updatedProfile = await _userService.GetProfileAsync(userId);

        //        return Ok(new ApiResponse<UserProfileDto>
        //        {
        //            StatusCode = 200,
        //            Message = "تم تحديث الملف الشخصي بنجاح",
        //            Data = updatedProfile
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new ApiResponse<object>
        //        {
        //            StatusCode = 400,
        //            Message = $"حدث خطأ أثناء تحديث الملف الشخصي: {ex.Message}",
        //            Data = null
        //        });
        //    }
        //}

        //[Authorize]
        //[HttpPut]
        //public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
        //{
        //    var userId = GetUserId();

        //    // 1️⃣ تحديث البيانات
        //    await _userService.UpdateProfileAsync(userId, dto);

        //    // 2️⃣ رفع الصورة لو موجودة
        //    if (dto.ProfileImage != null && dto.ProfileImage.Length > 0)
        //    {
        //        var allowed = new[] { ".jpg", ".jpeg", ".png" };
        //        var ext = Path.GetExtension(dto.ProfileImage.FileName).ToLower();

        //        if (!allowed.Contains(ext))
        //            return BadRequest("نوع الصورة غير مدعوم");

        //        var profile = await _userService.GetProfileAsync(userId);

        //        // حذف الصورة القديمة
        //        if (!string.IsNullOrEmpty(profile.ProfileImageUrl) &&
        //            !profile.ProfileImageUrl.Contains("default.png"))
        //        {
        //            var oldImagePath = Path.Combine(
        //                Directory.GetCurrentDirectory(),
        //                "wwwroot",
        //                profile.ProfileImageUrl.TrimStart('/').Replace("/", "\\")
        //            );

        //            if (System.IO.File.Exists(oldImagePath))
        //                System.IO.File.Delete(oldImagePath);
        //        }

        //        // رفع الصورة الجديدة
        //        var fileName = $"{Guid.NewGuid()}{ext}";
        //        var folderPath = Path.Combine(
        //            Directory.GetCurrentDirectory(),
        //            "wwwroot/images/profile"
        //        );

        //        Directory.CreateDirectory(folderPath);

        //        var filePath = Path.Combine(folderPath, fileName);
        //        using var stream = new FileStream(filePath, FileMode.Create);
        //        await dto.ProfileImage.CopyToAsync(stream);

        //        var imageUrl = $"/images/profile/{fileName}";
        //        await _userService.UpdateProfileImageAsync(userId, imageUrl);
        //    }

        //    return Ok(new ApiResponse<string>
        //    {
        //        StatusCode = 200,
        //        Message = "تم تحديث الملف الشخصي بنجاح",
        //        Data = null
        //    });
        //}



        //[HttpGet]
        //public async Task<IActionResult> GetProfile()
        //{
        //    var profile = await _userService.GetProfileAsync(GetUserId());

        //    return Ok(new ApiResponse<UserProfileDto>
        //    {
        //        StatusCode = 200,
        //        Message = "تم جلب بيانات الملف الشخصي",
        //        Data = profile
        //    });
        //}

        //[HttpPut]
        //public async Task<IActionResult> UpdateProfile(UpdateUserProfileDto dto)
        //{
        //    await _userService.UpdateProfileAsync(GetUserId(), dto);

        //    return Ok(new ApiResponse<string>
        //    {
        //        StatusCode = 200,
        //        Message = "تم تعديل البيانات بنجاح",
        //        Data = null
        //    });

        //}

        //[HttpPost("upload-image")]
        //public async Task<IActionResult> UploadImage(IFormFile image)
        //{
        //    if (image == null || image.Length == 0)
        //        return BadRequest("الصورة غير صالحة");

        //    var allowed = new[] { ".jpg", ".jpeg", ".png" };
        //    var ext = Path.GetExtension(image.FileName).ToLower();

        //    if (!allowed.Contains(ext))
        //        return BadRequest("نوع الصورة غير مدعوم");

        //    var userId = GetUserId();

        //    // 1️⃣ نجيب البروفايل الحالي
        //    var profile = await _userService.GetProfileAsync(userId);

        //    // 2️⃣ نحذف الصورة القديمة لو موجودة ومش default
        //    if (!string.IsNullOrEmpty(profile.ProfileImageUrl) &&
        //        !profile.ProfileImageUrl.Contains("default.png"))
        //    {
        //        var oldImagePath = Path.Combine(
        //            Directory.GetCurrentDirectory(),
        //            "wwwroot",
        //            profile.ProfileImageUrl.TrimStart('/').Replace("/", "\\")
        //        );

        //        if (System.IO.File.Exists(oldImagePath))
        //            System.IO.File.Delete(oldImagePath);
        //    }

        //    // 3️⃣ نرفع الصورة الجديدة
        //    var fileName = $"{Guid.NewGuid()}{ext}";
        //    var folderPath = Path.Combine(
        //        Directory.GetCurrentDirectory(),
        //        "wwwroot/images/profile"
        //    );

        //    Directory.CreateDirectory(folderPath);

        //    var filePath = Path.Combine(folderPath, fileName);
        //    using var stream = new FileStream(filePath, FileMode.Create);
        //    await image.CopyToAsync(stream);

        //    // 4️⃣ نحدّث الـ DB بالمسار الجديد
        //    var imageUrl = $"/images/profile/{fileName}";
        //    await _userService.UpdateProfileImageAsync(userId, imageUrl);

        //    return Ok(new ApiResponse<string>
        //    {
        //        StatusCode = 200,
        //        Message = "تم رفع الصورة بنجاح",
        //        Data = imageUrl
        //    });
        //}




    }

}
