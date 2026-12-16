using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Models.DTOs.Common;
using QuanLyBanHang.Models.Enums;

namespace QuanLyBanHang.Controllers.Api
{
    /// <summary>
    /// Base Controller quản lý thông tin Claims từ JWT và chuẩn hóa ApiResponse.
    /// </summary>
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected int? CurrentUserId
        {
            get
            {
                var sub = User?.FindFirst(ClaimTypes.NameIdentifier);
                return sub != null && int.TryParse(sub.Value, out var id) ? id : (int?)null;
            }
        }

        protected string CurrentUserRole
        {
            get
            {
                return User?.FindFirst(ClaimTypes.Role)?.Value;
            }
        }

        protected string CurrentUserName
        {
            get
            {
                return User?.FindFirst(ClaimTypes.Name)?.Value;
            }
        }

        protected bool IsManager
        {
            get
            {
                return CurrentUserRole == VaiTro.QuanLy.ToString()
                    || (User != null && User.IsInRole(VaiTro.QuanLy.ToString()));
            }
        }

        protected IActionResult OkApi<T>(T data, string message = "Thành công")
        {
            return Ok(ApiResponse<T>.Ok(data, message));
        }

        protected IActionResult CreatedApi<T>(T data, string message = "Tạo mới thành công")
        {
            return StatusCode(StatusCodes.Status201Created, ApiResponse<T>.Ok(data, message));
        }
    }
}
