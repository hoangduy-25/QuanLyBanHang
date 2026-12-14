using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using QuanLyBanHang.Models.DTOs.BaoCao;
using QuanLyBanHang.Models.DTOs.DanhGia;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Models.Enums;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Services
{
    public class MaGiamGiaDanhGiaBaoCaoServiceTests
    {
        [Fact]
        public async Task XoaMaGiamGia_DaDuocDungTrongDonHang_ChiAnHienThiKhongXoaMem()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mgg = new MaGiamGia { Id = 1, Ma = "WELCOME10", HienThi = true, IsDeleted = false };
            bundle.MaGiamGias.Setup(r => r.GetActiveByIdAsync(1)).ReturnsAsync(mgg);
            bundle.MaGiamGias.Setup(r => r.HasBeenUsedInDonHangAsync(1)).ReturnsAsync(true);
            var service = new MaGiamGiaService(bundle.Uow.Object);

            // Act
            var msg = await service.XoaAsync(1);

            // Assert
            Assert.False(mgg.HienThi);
            Assert.False(mgg.IsDeleted);
            Assert.Contains("Ngừng áp dụng", msg);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task XoaMaGiamGia_ChuaTungDuocDung_ThucHienSoftDelete()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var mgg = new MaGiamGia { Id = 2, Ma = "TEST50", HienThi = true, IsDeleted = false };
            bundle.MaGiamGias.Setup(r => r.GetActiveByIdAsync(2)).ReturnsAsync(mgg);
            bundle.MaGiamGias.Setup(r => r.HasBeenUsedInDonHangAsync(2)).ReturnsAsync(false);
            var service = new MaGiamGiaService(bundle.Uow.Object);

            // Act
            await service.XoaAsync(2);

            // Assert
            Assert.True(mgg.IsDeleted);
            Assert.False(mgg.HienThi);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task XoaDanhGia_CoPhanHoiKemTheo_SoftDeleteCaDanhGiaVaPhanHoi()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var phanHoi = new PhanHoiDanhGia { Id = 10, DanhGiaId = 5, IsDeleted = false };
            var thich = new ThichDanhGia { TaiKhoanId = 6, DanhGiaId = 5 };
            var dg = new DanhGia
            {
                Id = 5,
                TaiKhoanId = 4,
                IsDeleted = false,
                PhanHoiDanhGias = new List<PhanHoiDanhGia> { phanHoi },
                ThichDanhGias = new List<ThichDanhGia> { thich }
            };
            bundle.DanhGias.Setup(r => r.GetActiveDetailByIdAsync(5)).ReturnsAsync(dg);
            var service = new DanhGiaService(bundle.Uow.Object);

            // Act
            await service.XoaAsync(1, VaiTro.QuanLy.ToString(), 5, new XoaDanhGiaRequest { LyDoXoa = "Vi phạm" });

            // Assert
            Assert.True(dg.IsDeleted);
            Assert.True(phanHoi.IsDeleted);
            bundle.DanhGias.Verify(r => r.RemoveThich(thich), Times.Once);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ThichDanhGia_TuThichDanhGiaCuaMinh_NemBadRequestException()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DanhGias.Setup(r => r.GetActiveDetailByIdAsync(9)).ReturnsAsync(new DanhGia { Id = 9, TaiKhoanId = 4 });
            var service = new DanhGiaService(bundle.Uow.Object);

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() => service.ThichAsync(4, 9));
        }

        [Fact]
        public async Task XemSanPhamTonLau_SoNgayKhongDuong_NemBadRequestException()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var service = new BaoCaoService(bundle.Uow.Object);

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() =>
                service.XemSanPhamTonLauAsync(new SanPhamTonLauQuery { SoNgayKhongBan = 0 }));
        }

        [Fact]
        public async Task XemTongQuan_TuNgaySauDenNgay_NemBadRequestException()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var service = new BaoCaoService(bundle.Uow.Object);
            var now = DateTimeOffset.Now;

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() =>
                service.XemTongQuanAsync(now.AddDays(5), now));
        }
    }
}
