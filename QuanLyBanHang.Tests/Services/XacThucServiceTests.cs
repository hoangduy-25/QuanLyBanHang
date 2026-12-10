using System;
using System.Threading.Tasks;
using Moq;
using QuanLyBanHang.Models.DTOs.XacThuc;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Models.Enums;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Helpers;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Services
{
    public class XacThucServiceTests
    {
        [Fact]
        public async Task DangNhap_ThongTinHopLe_TraVeTokenVersionVaResetBoDem()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var tk = new TaiKhoan
            {
                Id = 4,
                HoTen = "Phạm Đức Huy",
                Email = "huy@gmail.com",
                VaiTro = VaiTro.KhachHang.ToString(),
                TrangThai = TrangThaiTaiKhoan.HoatDong.ToString(),
                MatKhauHash = PasswordHasher.Hash("Abc12345"),
                SoLanDangNhapSai = 2,
                TokenVersion = 3
            };
            bundle.TaiKhoans.Setup(r => r.GetByEmailOrPhoneAsync("huy@gmail.com")).ReturnsAsync(tk);
            var service = new XacThucService(bundle.Uow.Object);

            // Act
            var res = await service.DangNhapAsync(new DangNhapRequest { TaiKhoan = "huy@gmail.com", MatKhau = "Abc12345" });

            // Assert
            Assert.Equal(4, res.TaiKhoanId);
            Assert.Equal(3, res.TokenVersion);
            Assert.Equal(0, tk.SoLanDangNhapSai);
            Assert.Null(tk.KhoaTamDen);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DangNhap_SaiMatKhauLanThu5_KhoaTamDung5Phut()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var tk = new TaiKhoan
            {
                Id = 5,
                Email = "kh@gmail.com",
                VaiTro = VaiTro.KhachHang.ToString(),
                TrangThai = TrangThaiTaiKhoan.HoatDong.ToString(),
                MatKhauHash = PasswordHasher.Hash("Dung12345"),
                SoLanDangNhapSai = 4
            };
            bundle.TaiKhoans.Setup(r => r.GetByEmailOrPhoneAsync("kh@gmail.com")).ReturnsAsync(tk);
            var service = new XacThucService(bundle.Uow.Object);

            // Act & Assert
            var before = DateTimeOffset.Now;
            var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.DangNhapAsync(new DangNhapRequest { TaiKhoan = "kh@gmail.com", MatKhau = "SaiMatKhau" }));

            Assert.Contains("5 phút", ex.Message);
            Assert.Equal(0, tk.SoLanDangNhapSai);
            Assert.NotNull(tk.KhoaTamDen);
            Assert.InRange(tk.KhoaTamDen.Value, before.AddMinutes(4.5), before.AddMinutes(5.5));
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task QuenMatKhau_SaiCauTraLoiLanThu5_KhoaBaoMat5Phut()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var tk = new TaiKhoan
            {
                Id = 6,
                Email = "kh2@gmail.com",
                TrangThai = TrangThaiTaiKhoan.HoatDong.ToString(),
                CauHoiBaoMat = "Món ăn yêu thích?",
                CauTraLoiHash = PasswordHasher.HashSecurityAnswer("Bún chả"),
                SoLanSaiBaoMat = 4
            };
            bundle.TaiKhoans.Setup(r => r.GetByEmailOrPhoneAsync("kh2@gmail.com")).ReturnsAsync(tk);
            var service = new XacThucService(bundle.Uow.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.QuenMatKhauAsync(new QuenMatKhauRequest
                {
                    TaiKhoan = "kh2@gmail.com",
                    CauTraLoiBaoMat = "Sai rồi",
                    MatKhauMoi = "Moi123456",
                    XacNhanMatKhauMoi = "Moi123456"
                }));

            Assert.Contains("5 phút", ex.Message);
            Assert.Equal(0, tk.SoLanSaiBaoMat);
            Assert.NotNull(tk.KhoaBaoMatDen);
        }

        [Fact]
        public async Task QuenMatKhau_DungCauTraLoi_CapNhatMatKhauVaTangTokenVersion()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var tk = new TaiKhoan
            {
                Id = 7,
                Email = "kh3@gmail.com",
                TrangThai = TrangThaiTaiKhoan.HoatDong.ToString(),
                CauHoiBaoMat = "Món ăn yêu thích?",
                CauTraLoiHash = PasswordHasher.HashSecurityAnswer("Phở bò"),
                MatKhauHash = PasswordHasher.Hash("Cu123456"),
                SoLanSaiBaoMat = 2,
                TokenVersion = 1
            };
            bundle.TaiKhoans.Setup(r => r.GetByEmailOrPhoneAsync("kh3@gmail.com")).ReturnsAsync(tk);
            var service = new XacThucService(bundle.Uow.Object);

            // Act
            await service.QuenMatKhauAsync(new QuenMatKhauRequest
            {
                TaiKhoan = "kh3@gmail.com",
                CauTraLoiBaoMat = "phở bò",
                MatKhauMoi = "Moi123456",
                XacNhanMatKhauMoi = "Moi123456"
            });

            // Assert
            Assert.Equal(2, tk.TokenVersion);
            Assert.Equal(0, tk.SoLanSaiBaoMat);
            Assert.Null(tk.KhoaBaoMatDen);
            Assert.True(PasswordHasher.Verify("Moi123456", tk.MatKhauHash));
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DangXuat_TaiKhoanTonTai_TangTokenVersionDeThuHoiJwt()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var tk = new TaiKhoan { Id = 10, TokenVersion = 4 };
            bundle.TaiKhoans.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(tk);
            var service = new XacThucService(bundle.Uow.Object);

            // Act
            await service.DangXuatAsync(10);

            // Assert
            Assert.Equal(5, tk.TokenVersion);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public void LayDanhSachCauHoiBaoMat_TraVeDanhSachMauDeDemo()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var service = new XacThucService(bundle.Uow.Object);

            // Act
            var questions = service.LayDanhSachCauHoiBaoMat();

            // Assert
            Assert.NotEmpty(questions);
            Assert.Contains("Món ăn yêu thích?", questions);
        }
    }
}
