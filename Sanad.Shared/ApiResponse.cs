using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Shared
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        // جديد
        public bool IsSuccess { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponse<T> Success(T data, string message = "تمت العملية بنجاح", int statusCode = 200)
            => new() { IsSuccess = true, StatusCode = statusCode, Message = message, Data = data };

        public static ApiResponse<T> Created(T data, string message = "تم الإنشاء بنجاح")
            => new() { IsSuccess = true, StatusCode = 201, Message = message, Data = data };

        public static ApiResponse<T> NotFound(string message = "العنصر غير موجود")
            => new() { IsSuccess = false, StatusCode = 404, Message = message };

        public static ApiResponse<T> BadRequest(string message = "طلب غير صحيح", List<string>? errors = null)
            => new() { IsSuccess = false, StatusCode = 400, Message = message, Errors = errors };

        public static ApiResponse<T> ValidationError(List<string> errors)
            => new() { IsSuccess = false, StatusCode = 422, Message = "خطأ في التحقق من البيانات", Errors = errors };

        public static ApiResponse<T> Unauthorized(string message = "غير مصرح لك بهذه العملية")
            => new() { IsSuccess = false, StatusCode = 401, Message = message };

        public static ApiResponse<T> ServerError(string message = "حدث خطأ في الخادم")
            => new() { IsSuccess = false, StatusCode = 500, Message = message };
    }
}

