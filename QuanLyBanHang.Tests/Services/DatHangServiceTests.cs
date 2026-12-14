using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using QuanLyBanHang.Models.DTOs.DatHang;
using QuanLyBanHang.Models.DTOs.GioHang;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Models.Enums;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Services.Interfaces;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Services
{
    public class DatHangServiceTests
    {
        [Fact]
        public async Task ChonDiaChi_DiaChiThanhPhoHaNoi_TraVeHoTroGiaoHangTrue()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mockGioHang = new Mock<IGioHangService>();
            bundle.DiaChis.Setup(r => r.GetByIdAndOwnerAsync(1, 4)).ReturnsAsync(new DiaChiNhanHang
            {
                Id = 1,
                TaiKhoanId = 4,
                TenNguoiNhan = "Phạm Đức Huy",
                SoDienThoai = "0912345671",
                TinhThanh = "Thành phố Hà Nội",
                QuanHuyen = "Huyện Đông Anh",
                PhuongXa = "Xã Cổ Loa",
                DiaChiCuThe = "Xóm Chùa"
            });
            var service = new DatHangService(bundle.Uow.Object, mockGioHang.Object);

            // Act
            var res = await service.ChonDiaChiAsync(4, new ChonDiaChiRequest { DiaChiId = 1 });

            // Assert
            Assert.True(res.HoTroGiaoHang);
            Assert.Contains("Thành phố Hà Nội", res.DiaChiGiaoHang);
        }

        [Fact]
        public async Task ChonPhuongThucThanhToan_CodGiaTriDonLon_KhongBiChanHanMuc()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mockGioHang = new Mock<IGioHangService>();
            mockGioHang.Setup(g => g.XemGioHangAsync(4)).ReturnsAsync(new GioHangResponse
            {
                TongTienTamTinh = 85000000m
            });
            var service = new DatHangService(bundle.Uow.Object, mockGioHang.Object);

            // Act
            var res = await service.ChonPhuongThucThanhToanAsync(4, new ChonPhuongThucThanhToanRequest
            {
                PhuongThucThanhToan = PhuongThucThanhToan.KhiNhanHang.ToString()
            });

            // Assert
            Assert.Equal("KhiNhanHang", res.PhuongThucThanhToan);
        }

        [Fact]
        public async Task XacNhanDatHang_DiaChiNgoaiHaNoi_NemBadRequestVaKhongTaoDon()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mockGioHang = new Mock<IGioHangService>();
            bundle.DiaChis.Setup(r => r.GetByIdAndOwnerAsync(2, 4)).ReturnsAsync(new DiaChiNhanHang
            {
                Id = 2,
                TaiKhoanId = 4,
                TinhThanh = "Hải Phòng",
                QuanHuyen = "Quận Ngô Quyền",
                PhuongXa = "Phường Máy Tơ",
                DiaChiCuThe = "Số 1"
            });
            var service = new DatHangService(bundle.Uow.Object, mockGioHang.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
                service.XacNhanDatHangAsync(4, new XacNhanDatHangRequest
                {
                    DiaChiId = 2,
                    PhuongThucThanhToan = PhuongThucThanhToan.KhiNhanHang.ToString()
                }));

            Assert.Contains("Thành phố Hà Nội", ex.Message);
            bundle.DonHangs.Verify(r => r.Add(It.IsAny<DonHang>()), Times.Never);
        }

        [Fact]
        public async Task XacNhanDatHang_CodDonLonTaiHaNoi_TaoDonTruKhoVaCommitTransaction()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mockGioHang = new Mock<IGioHangService>();
            bundle.DiaChis.Setup(r => r.GetByIdAndOwnerAsync(1, 4)).ReturnsAsync(new DiaChiNhanHang
            {
                Id = 1,
                TaiKhoanId = 4,
                TenNguoiNhan = "Phạm Đức Huy",
                SoDienThoai = "0912345671",
                TinhThanh = "Thành phố Hà Nội",
                QuanHuyen = "Quận Cầu Giấy",
                PhuongXa = "Phường Dịch Vọng",
                DiaChiCuThe = "Số 15 Ngõ 68"
            });

            var sp = new SanPham { Id = 1, Ten = "iPhone 16 Pro Max", GiaBan = 32990000m, HienThi = true, IsDeleted = false };
            var ct = new ChiTietGioHang { GioHangId = 1, SanPhamId = 1, SoLuong = 2, SanPham = sp };
            bundle.GioHangs.Setup(r => r.GetByTaiKhoanIdWithDetailsAsync(4)).ReturnsAsync(new GioHang
            {
                Id = 1,
                TaiKhoanId = 4,
                ChiTietGioHangs = new List<ChiTietGioHang> { ct }
            });
            var tonKho = new TonKho { Id = 10, SanPhamId = 1, SoLuongTon = 8 };
            bundle.Khos.Setup(r => r.GetBySanPhamIdAsync(1)).ReturnsAsync(tonKho);

            var service = new DatHangService(bundle.Uow.Object, mockGioHang.Object);

            // Act
            var res = await service.XacNhanDatHangAsync(4, new XacNhanDatHangRequest
            {
                DiaChiId = 1,
                PhuongThucThanhToan = PhuongThucThanhToan.KhiNhanHang.ToString()
            });

            // Assert
            Assert.Equal(65980000m, res.TongThanhToan);
            Assert.Equal("ChoXacNhan", res.TrangThai);
            Assert.Equal(6, tonKho.SoLuongTon);
            bundle.DonHangs.Verify(r => r.Add(It.IsAny<DonHang>()), Times.Once);
            bundle.Khos.Verify(r => r.AddBienDong(It.Is<BienDongKho>(b => b.Loai == "XuatBan" && b.SoLuongThayDoi == 2)), Times.Once);
            bundle.Uow.Verify(u => u.CommitTransaction(), Times.Once);
        }

        [Fact]
        public async Task XacNhanDatHang_ThanhToanTrucTuyenMoPhongThatBai_NemBadRequestVaGiuNguyenGioHang()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mockGioHang = new Mock<IGioHangService>();
            bundle.DiaChis.Setup(r => r.GetByIdAndOwnerAsync(1, 4)).ReturnsAsync(new DiaChiNhanHang
            {
                Id = 1,
                TaiKhoanId = 4,
                TenNguoiNhan = "Phạm Đức Huy",
                SoDienThoai = "0912345671",
                TinhThanh = "Thành phố Hà Nội",
                QuanHuyen = "Quận Cầu Giấy",
                PhuongXa = "Phường Dịch Vọng",
                DiaChiCuThe = "Số 15 Ngõ 68"
            });

            var sp = new SanPham { Id = 1, Ten = "iPhone 16 Pro Max", GiaBan = 32990000m, HienThi = true, IsDeleted = false };
            var ct = new ChiTietGioHang { GioHangId = 1, SanPhamId = 1, SoLuong = 1, SanPham = sp };
            bundle.GioHangs.Setup(r => r.GetByTaiKhoanIdWithDetailsAsync(4)).ReturnsAsync(new GioHang
            {
                Id = 1,
                TaiKhoanId = 4,
                ChiTietGioHangs = new List<ChiTietGioHang> { ct }
            });

            var service = new DatHangService(bundle.Uow.Object, mockGioHang.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
                service.XacNhanDatHangAsync(4, new XacNhanDatHangRequest
                {
                    DiaChiId = 1,
                    PhuongThucThanhToan = PhuongThucThanhToan.ChuyenKhoan.ToString(),
                    MoPhongThanhToanThanhCong = false
                }));

            Assert.Contains("thất bại", ex.Message);
            bundle.DonHangs.Verify(r => r.Add(It.IsAny<DonHang>()), Times.Never);
            bundle.GioHangs.Verify(r => r.RemoveChiTiet(It.IsAny<ChiTietGioHang>()), Times.Never);
        }
    }
}
