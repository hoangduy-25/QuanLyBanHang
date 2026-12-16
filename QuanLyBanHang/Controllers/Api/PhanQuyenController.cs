using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.Rbac;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Implementations;

namespace QuanLyBanHang.Controllers.Api
{
    /// <summary>
    /// Quản trị và tra cứu phân quyền RBAC động theo Role và Permission (tainguyen.hanhdong).
    /// </summary>
    [Route("api/phan-quyen")]
    public class PhanQuyenController : BaseApiController
    {
        private readonly RbacAuthorizationService _rbacService;

        public PhanQuyenController(RbacAuthorizationService rbacService = null)
        {
            _rbacService = rbacService ?? new RbacAuthorizationService();
        }

        // GET /api/phan-quyen/toi (Mọi tài khoản đã đăng nhập)
        [HttpGet("toi")]
        [JwtAuthorize]
        public IActionResult LayQuyenCuaToi()
        {
            var userId = CurrentUserId.Value;
            if (JwtAuthorizeAttribute.PermissionResolverForTests != null)
            {
                return OkApi(JwtAuthorizeAttribute.PermissionResolverForTests(userId, CurrentUserRole));
            }

            var access = _rbacService.GetUserAccess(userId, CurrentUserRole);
            if (!access.Roles.Any() && User != null)
            {
                access.Roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();
                access.Permissions = RbacPermissionCatalog.GetDefaultPermissionsForRoles(access.Roles);
            }
            return OkApi(access);
        }

        // GET /api/phan-quyen/roles (Chỉ Quản lý / quyền rbac.manage)
        [HttpGet("roles")]
        [JwtAuthorize(Permission = Permissions.RbacManage)]
        public async Task<IActionResult> XemDanhSachRoles()
        {
            var roles = await _rbacService.GetAllRolesAsync();
            return OkApi(roles);
        }

        // GET /api/phan-quyen/permissions (Chỉ Quản lý / quyền rbac.manage)
        [HttpGet("permissions")]
        [JwtAuthorize(Permission = Permissions.RbacManage)]
        public async Task<IActionResult> XemDanhSachPermissions()
        {
            var perms = await _rbacService.GetAllPermissionsAsync();
            return OkApi(perms);
        }

        // PUT /api/phan-quyen/roles/{roleId}/permissions (Cập nhật Permission động trong DB)
        [HttpPut("roles/{roleId:int}/permissions")]
        [JwtAuthorize(Permission = Permissions.RbacManage)]
        public async Task<IActionResult> CapNhatQuyenChoRole(int roleId, [FromBody] CapNhatRolePermissionsRequest request)
        {
            if (request == null || request.Permissions == null)
                throw new BadRequestException("Danh sách permission không hợp lệ.");

            var updated = await _rbacService.UpdateRolePermissionsAsync(roleId, request.Permissions);
            return OkApi(updated, "Cập nhật danh sách quyền cho vai trò thành công.");
        }
    }
}
