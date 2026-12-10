using QuanLyBanHang.Data;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Models.DTOs.Common;
using QuanLyBanHang.Models.DTOs.Rbac;
using QuanLyBanHang.Services.Implementations;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace QuanLyBanHang.Infrastructure.Filters
{
    /// <summary>
    /// Xác thực JWT Bearer Token và phân quyền RBAC theo Permission động (từ DB) hoặc VaiTro.
    /// Đặt Optional = true cho các API công khai nhưng có hành vi khác nhau nếu người dùng đã đăng nhập.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class JwtAuthorizeAttribute : AuthorizationFilterAttribute
    {
        internal sealed class AuthUserState
        {
            public string TrangThai { get; set; }
            public string MatKhauHash { get; set; }
            public int TokenVersion { get; set; }
            public string VaiTro { get; set; }
        }

        internal static Func<int, AuthUserState> AuthStateResolverForTests { get; set; }
        internal static Func<int, string, UserAccessInfo> PermissionResolverForTests { get; set; }

        public string Roles { get; set; }
        public string Permission { get; set; }
        public bool Optional { get; set; }

        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var authHeader = actionContext.Request.Headers.Authorization;
            string token = (authHeader != null && string.Equals(authHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase))
                ? authHeader.Parameter
                : null;

            var principal = JwtTokenHelper.ValidateToken(token);
            int? authenticatedUserId = null;
            string fallbackRole = null;

            if (principal != null)
            {
                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var tokenStamp = principal.FindFirst("pst")?.Value;
                var tokenVersionClaim = principal.FindFirst("tv")?.Value;
                fallbackRole = principal.FindFirst(ClaimTypes.Role)?.Value;

                if (int.TryParse(userIdClaim, out var userId))
                {
                    AuthUserState userState;
                    if (AuthStateResolverForTests != null)
                    {
                        userState = AuthStateResolverForTests(userId);
                    }
                    else
                    {
                        using (var db = new QuanLyBanHangDbContext())
                        {
                            userState = db.TaiKhoans
                                .Where(t => t.Id == userId)
                                .Select(t => new AuthUserState
                                {
                                    TrangThai = t.TrangThai,
                                    MatKhauHash = t.MatKhauHash,
                                    TokenVersion = t.TokenVersion,
                                    VaiTro = t.VaiTro
                                })
                                .FirstOrDefault();
                        }
                    }

                    var currentStamp = (userState?.MatKhauHash ?? string.Empty).Split('.').LastOrDefault();
                    bool versionMismatch = !string.IsNullOrEmpty(tokenVersionClaim)
                        && (userState == null || tokenVersionClaim != userState.TokenVersion.ToString());
                    bool stampMismatch = !string.IsNullOrEmpty(tokenStamp) && tokenStamp != currentStamp;

                    if (userState == null || userState.TrangThai == "BiKhoa" || versionMismatch || stampMismatch)
                    {
                        principal = null;
                    }
                    else
                    {
                        authenticatedUserId = userId;
                        if (!string.IsNullOrWhiteSpace(userState.VaiTro))
                            fallbackRole = userState.VaiTro;
                    }
                }
            }

            if (principal != null)
            {
                actionContext.RequestContext.Principal = principal;
            }

            if (Optional)
                return;

            if (principal == null)
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Unauthorized,
                    ApiResponse<object>.Fail("Vui lòng đăng nhập để tiếp tục."));
                return;
            }

            // Kiểm tra Permission động (Policy-based / Permission-based RBAC)
            if (!string.IsNullOrWhiteSpace(Permission))
            {
                UserAccessInfo access;
                if (PermissionResolverForTests != null && authenticatedUserId.HasValue)
                {
                    access = PermissionResolverForTests(authenticatedUserId.Value, fallbackRole);
                }
                else if (authenticatedUserId.HasValue)
                {
                    access = new RbacAuthorizationService().GetUserAccess(authenticatedUserId.Value, fallbackRole);
                }
                else
                {
                    var tokenPerms = principal.FindAll("permission").Select(c => c.Value).ToList();
                    var tokenRoles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    access = new UserAccessInfo
                    {
                        Roles = tokenRoles,
                        Permissions = tokenPerms.Any()
                            ? tokenPerms
                            : RbacPermissionCatalog.GetDefaultPermissionsForRoles(tokenRoles)
                    };
                }

                var required = Permission.Trim();
                bool hasPermission = access != null && access.Permissions.Any(p =>
                    string.Equals(p, required, StringComparison.OrdinalIgnoreCase));

                if (!hasPermission)
                {
                    actionContext.Response = actionContext.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        ApiResponse<object>.Fail(string.Format("Bạn không có quyền '{0}' để thực hiện chức năng này.", required)));
                    return;
                }
            }

            // Hỗ trợ kiểm tra theo Roles nếu endpoint có khai báo thêm
            if (!string.IsNullOrWhiteSpace(Roles))
            {
                var allowedRoles = Roles.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(r => r.Trim())
                    .ToList();

                if (!allowedRoles.Any(r => principal.IsInRole(r)))
                {
                    actionContext.Response = actionContext.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        ApiResponse<object>.Fail("Bạn không có quyền thực hiện chức năng này."));
                }
            }
        }
    }
}
