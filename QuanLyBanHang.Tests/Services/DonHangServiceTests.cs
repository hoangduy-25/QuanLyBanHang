using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using QuanLyBanHang.Models.DTOs.DonHang;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Models.Enums;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Services
{
    public class DonHangServiceTests
    {
        [Fact]
        public async Task Huy_DonDangChuanBiDaThanhToanOnline_ChoPhepHuyHoanKhoVaResetDaThanhToan()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var tonKho = new TonKho { Id = 5, SanPhamId = 1, SoLuongTon = 10 };
            var voucher = new MaGiamGia { Id = 2, SoLuotDaDung = 3 };
            var dh = new DonHang
            {
                Id = 100,
                MaDon = "DH20261210001",
                TaiKhoanId = 4,
                TrangThai = TrangThaiDonHang.DangChuanBi.ToString(),
                PhuongThucThanhToan = PhuongThucThanhToan.ChuyenKhoan.ToString(),
                DaThanhToan = true,
                MaGiamGiaId = 2,
                ChiTietDonHangs = new List<ChiTietDonHang>
                {
                    new ChiTietDonHang { SanPhamId = 1, SoLuong = 2 }
                }
            };
            bundle.DonHangs.Setup(r => r.GetDetailByIdAsync(100)).ReturnsAsync(dh);
            bundle.Khos.Setup(r => r.GetBySanPhamIdAsync(1)).ReturnsAsync(tonKho);
            bundle.MaGiamGias.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(voucher);

            var service = new DonHangService(bundle.Uow.Object);

            // Act
            await service.HuyAsync(4, VaiTro.KhachHang.ToString(), 100, new HuyDonHangRequest
            {
                LyDoHuy = "Đổi ý đặt sản phẩm khác"
            });

            // Assert
            Assert.Equal("DaHuy", dh.TrangThai);
            Assert.False(dh.DaThanhToan);
            Assert.Equal(12, tonKho.SoLuongTon);
            Assert.Equal(2, voucher.SoLuotDaDung);
            bundle.Khos.Verify(r => r.AddBienDong(It.Is<BienDongKho>(b => b.Loai == "HoanDon" && b.SoLuongThayDoi == 2)), Times.Once);
            bundle.DonHangs.Verify(r => r.AddLichSu(It.Is<LichSuDonHang>(ls => ls.TrangThai == "DaHuy" && ls.GhiChu.Contains("hoàn tiền mô phỏng"))), Times.Once);
            bundle.Uow.Verify(u => u.CommitTransaction(), Times.Once);
        }

        [Fact]
        public async Task Huy_DonDangGiao_NemBadRequestVaKhongHoanKho()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DonHangs.Setup(r => r.GetDetailByIdAsync(101)).ReturnsAsync(new DonHang
            {
                Id = 101,
                TaiKhoanId = 4,
                TrangThai = TrangThaiDonHang.DangGiao.ToString()
            });
            var service = new DonHangService(bundle.Uow.Object);

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() =>
                service.HuyAsync(4, VaiTro.KhachHang.ToString(), 101, new HuyDonHangRequest { LyDoHuy = "Muốn hủy" }));

            bundle.Uow.Verify(u => u.BeginTransaction(), Times.Never);
        }

        [Fact]
        public async Task TraCuuHanhTrinhTheoMaDon_DungChuSoHuu_TraVeLichSuTheoThuTu()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var t1 = DateTimeOffset.Now.AddHours(-2);
            var t2 = DateTimeOffset.Now.AddHours(-1);
            bundle.DonHangs.Setup(r => r.GetByMaDonAsync("DH001")).ReturnsAsync(new DonHang
            {
                Id = 1,
                MaDon = "DH001",
                TaiKhoanId = 4,
                LichSuDonHangs = new List<LichSuDonHang>
                {
                    new LichSuDonHang { Id = 2, TrangThai = "DaXacNhan", ThoiDiem = t2, GhiChu = "Duyệt" },
                    new LichSuDonHang { Id = 1, TrangThai = "ChoXacNhan", ThoiDiem = t1, GhiChu = "Tạo" }
                }
            });
            var service = new DonHangService(bundle.Uow.Object);

            // Act
            var res = await service.TraCuuHanhTrinhTheoMaDonAsync(4, "DH001");

            // Assert
            Assert.Equal(2, res.Count);
            Assert.Equal("ChoXacNhan", res[0].TrangThai);
            Assert.Equal("DaXacNhan", res[1].TrangThai);
        }

        [Fact]
        public async Task TraCuuHanhTrinhTheoMaDon_DonCuaKhachKhac_NemNotFound()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DonHangs.Setup(r => r.GetByMaDonAsync("DH002")).ReturnsAsync(new DonHang
            {
                Id = 2,
                MaDon = "DH002",
                TaiKhoanId = 99
            });
            var service = new DonHangService(bundle.Uow.Object);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => service.TraCuuHanhTrinhTheoMaDonAsync(4, "DH002"));
        }

        [Fact]
        public async Task CapNhatTrangThai_HoanThanhDonCod_TuDongDanhDauDaThanhToan()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var dh = new DonHang
            {
                Id = 200,
                TrangThai = TrangThaiDonHang.DangGiao.ToString(),
                PhuongThucThanhToan = PhuongThucThanhToan.KhiNhanHang.ToString(),
                DaThanhToan = false
            };
            bundle.DonHangs.Setup(r => r.GetByIdAsync(200)).ReturnsAsync(dh);
            var service = new DonHangService(bundle.Uow.Object);

            // Act
            await service.CapNhatTrangThaiAsync(2, 200, new CapNhatTrangThaiDonHangRequest
            {
                TrangThaiMoi = TrangThaiDonHang.HoanThanh.ToString()
            });

            // Assert
            Assert.Equal("HoanThanh", dh.TrangThai);
            Assert.True(dh.DaThanhToan);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}
