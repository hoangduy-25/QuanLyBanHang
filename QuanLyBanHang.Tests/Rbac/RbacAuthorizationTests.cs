using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Newtonsoft.Json.Linq;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.Rbac;
using Xunit;

namespace QuanLyBanHang.Tests.Rbac
{
    /// <summary>
    /// Kiểm thử RBAC theo Tài liệu hướng dẫn phân quyền RBAC:
    /// Least Privilege, Separation of Duties, Multi-role JWT Claims, Dynamic Permission & Row-level Security.
    /// </summary>
    [Collection("IntegrationHttpPipeline")]
    public class RbacAuthorizationTests : IDisposable
    {
        private readonly HttpConfiguration _config;
        private readonly HttpServer _server;
        private readonly HttpClient _client;
        private readonly Dictionary<int, JwtAuthorizeAttribute.AuthUserState> _authStore;
        private readonly Dictionary<int, UserAccessInfo> _dynamicAccessStore;

        public RbacAuthorizationTests()
        {
            _authStore = new Dictionary<int, JwtAuthorizeAttribute.AuthUserState>
            {
                { 1, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "HoatDong", TokenVersion = 1, VaiTro = "QuanLy" } },
                { 2, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "HoatDong", TokenVersion = 1, VaiTro = "NhanVien" } },
                { 4, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "HoatDong", TokenVersion = 1, VaiTro = "KhachHang" } }
            };

            _dynamicAccessStore = new Dictionary<int, UserAccessInfo>
            {
                {
                    1, new UserAccessInfo
                    {
                        TaiKhoanId = 1,
                        Roles = new List<string> { "QuanLy" },
                        Permissions = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "QuanLy" })
                    }
                },
                {
                    2, new UserAccessInfo
                    {
                        TaiKhoanId = 2,
                        Roles = new List<string> { "NhanVien" },
                        Permissions = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "NhanVien" })
                    }
                },
                {
                    4, new UserAccessInfo
                    {
                        TaiKhoanId = 4,
                        Roles = new List<string> { "KhachHang" },
                        Permissions = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "KhachHang" })
                    }
                }
            };

            JwtAuthorizeAttribute.AuthStateResolverForTests = userId =>
                _authStore.TryGetValue(userId, out var s) ? s : null;
            JwtAuthorizeAttribute.PermissionResolverForTests = (userId, fallbackRole) =>
                _dynamicAccessStore.TryGetValue(userId, out var acc)
                    ? acc
                    : new UserAccessInfo { TaiKhoanId = userId };

            _config = new HttpConfiguration();
            WebApiConfig.Register(_config);
            _config.EnsureInitialized();
            _server = new HttpServer(_config);
            _client = new HttpClient(_server) { BaseAddress = new Uri("https://localhost/") };
        }

        public void Dispose()
        {
            JwtAuthorizeAttribute.AuthStateResolverForTests = null;
            JwtAuthorizeAttribute.PermissionResolverForTests = null;
            _client?.Dispose();
            _server?.Dispose();
            _config?.Dispose();
        }

        [Fact]
        public void LeastPrivilege_KhachHangMacDinh_ChiCoQuyenMuaHangKhongCoQuyenQuanTri()
        {
            // Arrange & Act
            var perms = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "KhachHang" });

            // Assert
            Assert.Contains(Permissions.AddressesManage, perms);
            Assert.Contains(Permissions.CheckoutExecute, perms);
            Assert.Contains(Permissions.OrdersCancel, perms);
            Assert.DoesNotContain(Permissions.ProductsCreate, perms);
            Assert.DoesNotContain(Permissions.OrdersConfirm, perms);
            Assert.DoesNotContain(Permissions.AccountsLock, perms);
            Assert.DoesNotContain(Permissions.ReportsView, perms);
            Assert.DoesNotContain(Permissions.RbacManage, perms);
        }

        [Fact]
        public void SeparationOfDuties_NhanVienVaQuanLy_TachBietQuyenDuyetDonVaBaoCao()
        {
            // Arrange & Act
            var nvPerms = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "NhanVien" });
            var qlPerms = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "QuanLy" });

            // Assert: Nhân viên duyệt đơn & cập nhật giao hàng nhưng không khóa tài khoản / xem báo cáo / quản trị RBAC
            Assert.Contains(Permissions.OrdersConfirm, nvPerms);
            Assert.Contains(Permissions.OrdersUpdateStatus, nvPerms);
            Assert.DoesNotContain(Permissions.AccountsLock, nvPerms);
            Assert.DoesNotContain(Permissions.ReportsView, nvPerms);
            Assert.DoesNotContain(Permissions.RbacManage, nvPerms);

            // Quản lý quản trị sản phẩm, kho, báo cáo, RBAC nhưng không duyệt đơn thay nhân viên hay đặt hàng hộ khách
            Assert.Contains(Permissions.ProductsCreate, qlPerms);
            Assert.Contains(Permissions.ReportsView, qlPerms);
            Assert.Contains(Permissions.RbacManage, qlPerms);
            Assert.DoesNotContain(Permissions.OrdersConfirm, qlPerms);
            Assert.DoesNotContain(Permissions.CheckoutExecute, qlPerms);
        }

        [Fact]
        public void MultiRole_MotUserNhieuVaiTro_KeThuaHopNhatQuyenKhongTrungLap()
        {
            // Arrange & Act
            var combined = RbacPermissionCatalog.GetDefaultPermissionsForRoles(new[] { "KhachHang", "NhanVien" });

            // Assert
            Assert.Contains(Permissions.CheckoutExecute, combined);
            Assert.Contains(Permissions.OrdersConfirm, combined);
            Assert.Equal(combined.Count, combined.Distinct().Count());
        }

        [Fact]
        public void JwtTokenHelper_NhungNhieuRoleVaPermission_ParseLaiDayDuClaims()
        {
            // Arrange
            var token = JwtTokenHelper.GenerateToken(
                2,
                "Lan Anh",
                "lananh@techshop.vn",
                "NhanVien",
                DateTimeOffset.Now.AddHours(1),
                null,
                1,
                new[] { "NhanVien", "CongTacVien" },
                new[] { Permissions.OrdersConfirm, Permissions.ReviewsReply });

            // Act
            var principal = JwtTokenHelper.ValidateToken(token);

            // Assert
            Assert.NotNull(principal);
            Assert.True(principal.IsInRole("NhanVien"));
            Assert.True(principal.IsInRole("CongTacVien"));
            var permClaims = principal.FindAll("permission").Select(c => c.Value).ToList();
            Assert.Contains(Permissions.OrdersConfirm, permClaims);
            Assert.Contains(Permissions.ReviewsReply, permClaims);
        }

        [Fact]
        public async Task DynamicPermission_ThuHoiQuyenReportsViewCuaQuanLy_BiChanNgay403()
        {
            // Arrange: Thu hồi động quyền reports.view của Quản lý trong store
            _dynamicAccessStore[1].Permissions.Remove(Permissions.ReportsView);
            var token = JwtTokenHelper.GenerateToken(1, "Quản lý", "admin@techshop.vn", "QuanLy", DateTimeOffset.Now.AddHours(1));
            var req = new HttpRequestMessage(HttpMethod.Get, "api/bao-cao/tong-quan");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var res = await _client.SendAsync(req);
            var json = JObject.Parse(await res.Content.ReadAsStringAsync());

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
            Assert.Contains(Permissions.ReportsView, json.Value<string>("message"));
        }

        [Fact]
        public async Task DynamicPermission_CapQuyenProductsCreateChoNhanVien_VuotQuaAuthorize()
        {
            // Arrange: Cấp thêm động quyền products.create cho Nhân viên (không sửa Controller)
            _dynamicAccessStore[2].Permissions.Add(Permissions.ProductsCreate);
            var token = JwtTokenHelper.GenerateToken(2, "Nhân viên", "nv@techshop.vn", "NhanVien", DateTimeOffset.Now.AddHours(1));
            var req = new HttpRequestMessage(HttpMethod.Post, "api/san-pham")
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act: Qua được bước RBAC AuthorizeAttribute, tới ValidateModel trả 400 thay vì 403
            var res = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        }

        [Fact]
        public async Task PhanQuyenToi_KhachHangDaDangNhap_TraVe200VaDanhSachPermissions()
        {
            // Arrange
            var token = JwtTokenHelper.GenerateToken(4, "Huy", "huy@gmail.com", "KhachHang", DateTimeOffset.Now.AddHours(1));
            var req = new HttpRequestMessage(HttpMethod.Get, "api/phan-quyen/toi");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var res = await _client.SendAsync(req);
            var json = JObject.Parse(await res.Content.ReadAsStringAsync());

            // Assert
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var perms = json["data"]?["permissions"]?.ToObject<List<string>>();
            Assert.NotNull(perms);
            Assert.Contains(Permissions.CheckoutExecute, perms);
            Assert.DoesNotContain(Permissions.RbacManage, perms);
        }

        [Fact]
        public async Task QuanTriRbacRoles_KhachHangGoiApi_BiChan403Forbidden()
        {
            // Arrange
            var token = JwtTokenHelper.GenerateToken(4, "Huy", "huy@gmail.com", "KhachHang", DateTimeOffset.Now.AddHours(1));
            var req = new HttpRequestMessage(HttpMethod.Get, "api/phan-quyen/roles");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var res = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        }

        [Fact]
        public void FallbackCatalog_GetDefaultRoleMatrix_ChuaDu3VaiTroChuan()
        {
            var matrix = RbacPermissionCatalog.GetDefaultRoleMatrix();

            Assert.Equal(3, matrix.Count);
            Assert.True(matrix.ContainsKey("KhachHang"));
            Assert.True(matrix.ContainsKey("NhanVien"));
            Assert.True(matrix.ContainsKey("QuanLy"));
            Assert.Contains(Permissions.RbacManage, matrix["QuanLy"]);
        }

        [Fact]
        public void FallbackCatalog_GetAllPermissionCodes_DayDuVaKhongTrungLap()
        {
            var codes = RbacPermissionCatalog.GetAllPermissionCodes();

            Assert.NotEmpty(codes);
            Assert.Equal(codes.Count, codes.Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Contains(Permissions.RbacManage, codes);
            Assert.Contains(Permissions.CheckoutExecute, codes);
            Assert.Contains(Permissions.OrdersConfirm, codes);
        }
    }
}
