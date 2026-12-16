using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using QuanLyBanHang.Data;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Integration
{
    /// <summary>
    /// Kiểm thử tích hợp HTTP pipeline & RBAC (401/403/400/200) bằng WebApplicationFactory&lt;Program&gt;
    /// theo hướng dẫn Phần 4 & Phần 5 của tài liệu kiểm thử API.
    /// </summary>
    [Collection("IntegrationHttpPipeline")]
    public class ApiIntegrationAndRbacTests : IDisposable
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;
        private readonly Dictionary<int, JwtAuthorizeAttribute.AuthUserState> _authStore;

        public ApiIntegrationAndRbacTests()
        {
            _authStore = new Dictionary<int, JwtAuthorizeAttribute.AuthUserState>
            {
                { 1, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "HoatDong", TokenVersion = 1, MatKhauHash = "100.S.H1" } },
                { 2, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "HoatDong", TokenVersion = 1, MatKhauHash = "100.S.H2" } },
                { 4, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "HoatDong", TokenVersion = 1, MatKhauHash = "100.S.H4" } },
                { 7, new JwtAuthorizeAttribute.AuthUserState { TrangThai = "BiKhoa",   TokenVersion = 1, MatKhauHash = "100.S.H7" } }
            };

            JwtAuthorizeAttribute.AuthStateResolverForTests = userId =>
                _authStore.TryGetValue(userId, out var state) ? state : null;

            _factory = new TestWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        public void Dispose()
        {
            JwtAuthorizeAttribute.AuthStateResolverForTests = null;
            _client?.Dispose();
            _factory?.Dispose();
        }

        private static string CreateBearerToken(int userId, string role, int tokenVersion = 1)
        {
            return JwtTokenHelper.GenerateToken(
                userId,
                $"User {userId}",
                $"user{userId}@hcshop.vn",
                role,
                DateTimeOffset.Now.AddHours(2),
                passwordStamp: null,
                tokenVersion: tokenVersion);
        }

        [Fact]
        public async Task DanhSachCauHoi_CongKhai_TraVe200VaJsonDungCauTruc()
        {
            // Arrange & Act
            var response = await _client.GetAsync("api/xac-thuc/danh-sach-cau-hoi");
            var bodyText = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(bodyText);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(json.Value<bool>("success"));
            var items = json["data"] as JArray;
            Assert.NotNull(items);
            Assert.Contains("Món ăn yêu thích?", items.ToObject<List<string>>());
        }

        [Theory]
        [InlineData("GET", "api/dia-chi")]
        [InlineData("POST", "api/xac-thuc/dang-xuat")]
        [InlineData("POST", "api/upload")]
        [InlineData("GET", "api/bao-cao/tong-quan")]
        [InlineData("GET", "api/don-hang/tra-cuu/DH001/hanh-trinh")]
        public async Task ProtectedEndpoint_KhongCoToken_TraVe401Unauthorized(string method, string url)
        {
            // Arrange
            var req = new HttpRequestMessage(new HttpMethod(method), url);

            // Act
            var response = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ProtectedEndpoint_TokenVersionCuSauDangXuat_TraVe401Unauthorized()
        {
            // Arrange: user 4 đã tăng TokenVersion lên 2 sau khi đăng xuất / đổi mật khẩu
            _authStore[4].TokenVersion = 2;
            var oldToken = CreateBearerToken(4, "KhachHang", tokenVersion: 1);

            var req = new HttpRequestMessage(HttpMethod.Get, "api/dia-chi");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", oldToken);

            // Act
            var response = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ProtectedEndpoint_TaiKhoanBiKhoa_TraVe401Unauthorized()
        {
            // Arrange: user 7 có TrangThai = BiKhoa
            var token = CreateBearerToken(7, "KhachHang", tokenVersion: 1);
            var req = new HttpRequestMessage(HttpMethod.Get, "api/dia-chi");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Theory]
        [InlineData("POST", "api/san-pham", 4, "KhachHang")]
        [InlineData("PATCH", "api/don-hang/1/xac-nhan", 4, "KhachHang")]
        [InlineData("GET", "api/bao-cao/tong-quan", 4, "KhachHang")]
        [InlineData("GET", "api/bao-cao/tong-quan", 2, "NhanVien")]
        [InlineData("GET", "api/dia-chi", 1, "QuanLy")]
        public async Task EndpointPhanQuyen_SaiVaiTro_TraVe403Forbidden(string method, string url, int userId, string role)
        {
            // Arrange
            var token = CreateBearerToken(userId, role);
            var req = new HttpRequestMessage(new HttpMethod(method), url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task ThemDiaChi_DuLieuKhongHopLe_ValidateModelTraVe400BadRequest()
        {
            // Arrange
            var token = CreateBearerToken(4, "KhachHang");
            var req = new HttpRequestMessage(HttpMethod.Post, "api/dia-chi")
            {
                Content = new StringContent("{\"tenNguoiNhan\":\"\",\"soDienThoai\":\"123\"}", Encoding.UTF8, "application/json")
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(req);
            var json = JObject.Parse(await response.Content.ReadAsStringAsync());

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.False(json.Value<bool>("success"));
        }

        [Fact]
        public async Task DangKy_ThieuTruongBatBuoc_ValidateModelTraVe400BadRequest()
        {
            // Arrange
            var req = new HttpRequestMessage(HttpMethod.Post, "api/xac-thuc/dang-ky")
            {
                Content = new StringContent("{\"email\":\"khong-hop-le\"}", Encoding.UTF8, "application/json")
            };

            // Act
            var response = await _client.SendAsync(req);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task HealthAndSwagger_HoatDongBinhThuong_TraVe200Ok()
        {
            var healthRes = await _client.GetAsync("health");
            Assert.Equal(HttpStatusCode.OK, healthRes.StatusCode);

            var swaggerRes = await _client.GetAsync("swagger/v1/swagger.json");
            var swaggerJson = JObject.Parse(await swaggerRes.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, swaggerRes.StatusCode);
            Assert.NotNull(swaggerJson["paths"]?["/api/san-pham"]);
            Assert.NotNull(swaggerJson["paths"]?["/api/phan-quyen/toi"]);
        }

        [Fact]
        public async Task StaticImageAndCorsLocalhost_TraVe200OkVaCorsHeaders()
        {
            var imgRes = await _client.GetAsync("images/products/iphone-16-pro-max.jpg");
            Assert.Equal(HttpStatusCode.OK, imgRes.StatusCode);

            var preflight = new HttpRequestMessage(HttpMethod.Options, "api/xac-thuc/danh-sach-cau-hoi");
            preflight.Headers.Add("Origin", "http://localhost:5173");
            preflight.Headers.Add("Access-Control-Request-Method", "GET");
            var corsRes = await _client.SendAsync(preflight);
            Assert.True(corsRes.IsSuccessStatusCode);
            Assert.True(corsRes.Headers.Contains("Access-Control-Allow-Origin"));
        }

        [Fact]
        public void DbContextModel_SqlServerVaPostgres_BuildModelHopLeKhongLoi()
        {
            var sqlOptions = new DbContextOptionsBuilder<QuanLyBanHangDbContext>()
                .UseSqlServer("Server=.\\SQLEXPRESS;Database=QuanLyBanHang;Integrated Security=True;TrustServerCertificate=True;")
                .Options;
            using (var sqlDb = new QuanLyBanHangDbContext(sqlOptions))
            {
                Assert.NotNull(sqlDb.Model.FindEntityType(typeof(QuanLyBanHang.Models.Entities.DonHang)));
                Assert.NotNull(sqlDb.Model.FindEntityType(typeof(QuanLyBanHang.Models.Entities.Role)));
            }

            var pgOptions = new DbContextOptionsBuilder<QuanLyBanHangDbContext>()
                .UseNpgsql("Host=localhost;Database=quanlybanhang;Username=postgres;Password=postgres")
                .Options;
            using (var pgDb = new QuanLyBanHangDbContext(pgOptions))
            {
                var donHangType = pgDb.Model.FindEntityType(typeof(QuanLyBanHang.Models.Entities.DonHang));
                Assert.NotNull(donHangType);
                Assert.Null(donHangType.GetSchema());
            }

            var memOptions = new DbContextOptionsBuilder<QuanLyBanHangDbContext>()
                .UseInMemoryDatabase("ReportSmokeDb_" + Guid.NewGuid())
                .Options;
            using (var memDb = new QuanLyBanHangDbContext(memOptions))
            {
                var summary = memDb.LayBaoCaoTongQuan(null, null);
                Assert.NotNull(summary);
                Assert.Equal(0, summary.TongDonHang);
            }
        }
    }
}
