using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QuanLyBanHang.Models.DTOs.Common;

namespace QuanLyBanHang.Infrastructure.Filters
{
    /// <summary>
    /// Tự động kiểm tra Data Annotations (ModelState) và trả về HTTP 400 theo định dạng ApiResponse thống nhất.
    /// </summary>
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ModelState != null && !context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(kv => kv.Value != null && kv.Value.Errors.Count > 0)
                    .ToDictionary(
                        kv => kv.Key,
                        kv => kv.Value.Errors.Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Dữ liệu không hợp lệ." : e.ErrorMessage).ToArray()
                    );

                context.Result = new JsonResult(ApiResponse<object>.Fail("Dữ liệu đầu vào không hợp lệ.", errors))
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
            }
        }
    }
}
