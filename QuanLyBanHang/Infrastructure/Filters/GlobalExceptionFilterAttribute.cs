using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QuanLyBanHang.Models.DTOs.Common;
using QuanLyBanHang.Services.Exceptions;

namespace QuanLyBanHang.Infrastructure.Filters
{
    /// <summary>
    /// Bắt lỗi toàn cục cho Web API: ánh xạ AppException sang mã HTTP tương ứng (400/401/403/404/409)
    /// và ẩn chi tiết kỹ thuật khi xảy ra lỗi hệ thống 500.
    /// </summary>
    public class GlobalExceptionFilterAttribute : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is AppException appEx)
            {
                context.Result = new JsonResult(ApiResponse<object>.Fail(appEx.Message, appEx.Details))
                {
                    StatusCode = (int)appEx.StatusCode
                };
                context.ExceptionHandled = true;
                return;
            }

            context.Result = new JsonResult(ApiResponse<object>.Fail("Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau."))
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
            context.ExceptionHandled = true;
        }
    }
}
