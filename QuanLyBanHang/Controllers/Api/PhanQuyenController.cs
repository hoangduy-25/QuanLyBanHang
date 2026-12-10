using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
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
    [RoutePrefix("api/phan-quyen")]
    public class PhanQuyenController : BaseApiController
    {
        private readonly RbacAuthorizationService _rbacService;

        public PhanQuyenController()
        {
            _rbacService = new RbacAuthorizationService();
        }

        // GET /api/phan-quyen/toi (Mọi tài khoản đã đăng nhập)
        [HttpGet, Route("toi")]
        [JwtAuthorize]
        public IHttpActionResult LayQuyenCuaToi()
        {
            var userId = CurrentUserId.Value;
            if (JwtAuthorizeAttribute.PermissionResolverForTests != null)
            {
                return OkApi(JwtAuthorizeAttribute.PermissionResolverForTests(userId, CurrentUserRole));
            }

            var access = _rbacService.GetUserAccess(userId, CurrentUserRole);
            if (!access.Roles.Any() && RequestContext?.Principal is ClaimsPrincipal principal)
            {
                access.Roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                access.Permissions = RbacPermissionCatalog.GetDefaultPermissionsForRoles(access.Roles);
            }
            return OkApi(access);
        }

        // GET /api/phan-quyen/roles (Chỉ Quản lý / quyền rbac.manage)
        [HttpGet, Route("roles")]
        [JwtAuthorize(Permission = Permissions.RbacManage)]
        public async Task<IHttpActionResult> XemDanhSachRoles()
        {
            var roles = await _rbacService.GetAllRolesAsync();
            return OkApi(roles);
        }

        // GET /api/phan-quyen/permissions (Chỉ Quản lý / quyền rbac.manage)
        [HttpGet, Route("permissions")]
        [JwtAuthorize(Permission = Permissions.RbacManage)]
        public async Task<IHttpActionResult> XemDanhSachPermissions()
        {
            var perms = await _rbacService.GetAllPermissionsAsync();
            return OkApi(perms);
        }

        // PUT /api/phan-quyen/roles/{roleId}/permissions (Cập nhật Permission động trong DB)
        [HttpPut, Route("roles/{roleId:int}/permissions")]
        [JwtAuthorize(Permission = Permissions.RbacManage)]
        public async Task<IHttpActionResult> CapNhatQuyenChoRole(int roleId, [FromBody] CapNhatRolePermissionsRequest request)
        {
            if (request == null || request.Permissions == null)
                throw new BadRequestException("Danh sách permission không hợp lệ.");

            var updated = await _rbacService.UpdateRolePermissionsAsync(roleId, request.Permissions);
            return OkApi(updated, "Cập nhật danh sách quyền cho vai trò thành công.");
        }
    }
}
