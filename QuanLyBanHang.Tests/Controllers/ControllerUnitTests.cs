using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using QuanLyBanHang.Controllers.Api;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Models.DTOs.Common;
using QuanLyBanHang.Models.DTOs.DonHang;
using QuanLyBanHang.Models.DTOs.SanPham;
using QuanLyBanHang.Models.DTOs.XacThuc;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Interfaces;
using Xunit;

namespace QuanLyBanHang.Tests.Controllers
{
    public class ControllerUnitTests
    {
        private static void SetupControllerUser(ControllerBase controller, int userId, string role, string name = "Test User")
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                        new Claim(ClaimTypes.Role, role),
                        new Claim(ClaimTypes.Name, name)
                    }, "Bearer"))
                }
            };
        }

        [Fact]
        public async Task XemChiTietSanPham_SanPhamTonTai_TraVe200OkVaDuLieu()
        {
            // Arrange
            var mockService = new Mock<ISanPhamService>();
            mockService.Setup(s => s.XemChiTietAsync(1, false)).ReturnsAsync(new SanPhamChiTietResponse
            {
                Id = 1,
                MaSanPham = "SP001",
                Ten = "iPhone 16 Pro Max",
                GiaBan = 32990000m,
                GiaNhap = 28500000m
            });
            var controller = new SanPhamController(mockService.Object);
            SetupControllerUser(controller, 4, "KhachHang");

            // Act
            var actionResult = await controller.XemChiTiet(1);
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var body = Assert.IsType<ApiResponse<SanPhamChiTietResponse>>(okResult.Value);

            // Assert
            Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
            Assert.True(body.Success);
            Assert.Equal(28500000m, body.Data.GiaNhap);
        }

        [Fact]
        public async Task ThemSanPham_QuanLyHopLe_TraVe201Created()
        {
            // Arrange
            var mockService = new Mock<ISanPhamService>();
            mockService.Setup(s => s.ThemAsync(It.IsAny<TaoSanPhamRequest>(), 1))
                .ReturnsAsync(new SanPhamChiTietResponse { Id = 12, MaSanPham = "SP012", GiaNhap = 500000m });
            var controller = new SanPhamController(mockService.Object);
            SetupControllerUser(controller, 1, "QuanLy");

            // Act
            var actionResult = await controller.Them(new TaoSanPhamRequest
            {
                DanhMucId = 1,
                MaSanPham = "SP012",
                Ten = "Tai nghe Test",
                GiaBan = 900000m,
                GiaNhap = 500000m
            });
            var contentResult = Assert.IsType<ObjectResult>(actionResult);
            var body = Assert.IsType<ApiResponse<SanPhamChiTietResponse>>(contentResult.Value);

            // Assert
            Assert.Equal(StatusCodes.Status201Created, contentResult.StatusCode);
            Assert.True(body.Success);
            Assert.Equal(12, body.Data.Id);
            mockService.Verify(s => s.ThemAsync(It.IsAny<TaoSanPhamRequest>(), 1), Times.Once);
        }

        [Fact]
        public async Task DangNhap_HopLe_SinhJwtChuaClaimTokenVersion()
        {
            // Arrange
            var mockService = new Mock<IXacThucService>();
            mockService.Setup(s => s.DangNhapAsync(It.IsAny<DangNhapRequest>())).ReturnsAsync(new DangNhapResponse
            {
                TaiKhoanId = 4,
                HoTen = "Phạm Đức Huy",
                Email = "duchuy@gmail.com",
                VaiTro = "KhachHang",
                RedirectUrl = "/",
                ExpiresAt = DateTimeOffset.Now.AddHours(8),
                PasswordStamp = "STAMP",
                TokenVersion = 7
            });
            var controller = new XacThucController(mockService.Object);
            controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

            // Act
            var actionResult = await controller.DangNhap(new DangNhapRequest { TaiKhoan = "duchuy@gmail.com", MatKhau = "123" });
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var body = Assert.IsType<ApiResponse<DangNhapResponse>>(okResult.Value);
            var principal = JwtTokenHelper.ValidateToken(body.Data.AccessToken);

            // Assert
            Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
            Assert.NotNull(principal);
            Assert.Equal("7", principal.FindFirst("tv")?.Value);
        }

        [Fact]
        public async Task TraCuuHanhTrinhTheoMaDon_HopLe_GoiServiceVaTraVe200Ok()
        {
            // Arrange
            var mockService = new Mock<IDonHangService>();
            mockService.Setup(s => s.TraCuuHanhTrinhTheoMaDonAsync(4, "DH2026001"))
                .ReturnsAsync(new List<LichSuDonHangItemResponse>
                {
                    new LichSuDonHangItemResponse { Id = 1, TrangThai = "ChoXacNhan" }
                });
            var controller = new DonHangController(mockService.Object);
            SetupControllerUser(controller, 4, "KhachHang");

            // Act
            var actionResult = await controller.TraCuuHanhTrinhTheoMaDon("DH2026001");
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var body = Assert.IsType<ApiResponse<List<LichSuDonHangItemResponse>>>(okResult.Value);

            // Assert
            Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
            Assert.Single(body.Data);
            mockService.Verify(s => s.TraCuuHanhTrinhTheoMaDonAsync(4, "DH2026001"), Times.Once);
        }

        [Fact]
        public async Task XoaSanPham_DangCoTrongGio_ServiceNemConflictException()
        {
            // Arrange
            var mockService = new Mock<ISanPhamService>();
            mockService.Setup(s => s.XoaAsync(10)).ThrowsAsync(new ConflictException("Đang trong giỏ"));
            var controller = new SanPhamController(mockService.Object);
            SetupControllerUser(controller, 1, "QuanLy");

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => controller.Xoa(10));
        }
    }
}
