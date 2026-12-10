using System.Threading.Tasks;
using Moq;
using QuanLyBanHang.Models.DTOs.SanPham;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Services
{
    public class SanPhamServiceTests
    {
        [Fact]
        public async Task Them_DuLieuHopLeCoGiaNhap_LuuSanPhamVaTonKhoBanDau()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DanhMucs.Setup(r => r.GetActiveByIdAsync(1)).ReturnsAsync(new DanhMuc { Id = 1, Ten = "Điện thoại" });
            bundle.SanPhams.Setup(r => r.ExistsMaSanPhamAsync("SP100", null)).ReturnsAsync(false);
            bundle.SanPhams.Setup(r => r.ExistsTenTrongDanhMucAsync(1, "iPhone Test", null)).ReturnsAsync(false);

            SanPham created = null;
            bundle.SanPhams.Setup(r => r.Add(It.IsAny<SanPham>())).Callback<SanPham>(s => { s.Id = 99; created = s; });
            bundle.SanPhams.Setup(r => r.GetDetailByIdAsync(99, false)).ReturnsAsync(() => created);

            var service = new SanPhamService(bundle.Uow.Object);

            // Act
            var res = await service.ThemAsync(new TaoSanPhamRequest
            {
                DanhMucId = 1,
                MaSanPham = "SP100",
                Ten = "iPhone Test",
                GiaBan = 20000000m,
                GiaNhap = 16500000m,
                SoLuongBanDau = 5,
                NguongToiThieu = 2,
                HienThi = true
            }, quanLyId: 1);

            // Assert
            Assert.NotNull(created);
            Assert.Equal(16500000m, created.GiaNhap);
            Assert.Equal(16500000m, res.GiaNhap);
            bundle.Khos.Verify(r => r.Add(It.Is<TonKho>(tk => tk.SoLuongTon == 5 && tk.NguongToiThieu == 2)), Times.Once);
            bundle.Khos.Verify(r => r.AddBienDong(It.Is<BienDongKho>(b => b.GiaNhap == 16500000m)), Times.Once);
            bundle.Uow.Verify(u => u.CommitTransaction(), Times.Once);
        }

        [Fact]
        public async Task Xoa_SanPhamDangTrongGioHang_ChanXoaVaNemConflictException()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.SanPhams.Setup(r => r.GetDetailByIdAsync(10, false)).ReturnsAsync(new SanPham { Id = 10, Ten = "Chuột" });
            bundle.SanPhams.Setup(r => r.HasDonHangAsync(10)).ReturnsAsync(false);
            bundle.GioHangs.Setup(r => r.HasSanPhamInAnyCartAsync(10)).ReturnsAsync(true);
            var service = new SanPhamService(bundle.Uow.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => service.XoaAsync(10));

            Assert.Contains("giỏ hàng", ex.Message);
            bundle.GioHangs.Verify(r => r.RemoveAllBySanPhamIdAsync(It.IsAny<int>()), Times.Never);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task Xoa_SanPhamChuaCoDonVaKhongTrongGioHang_XoaMemThanhCong()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            var sp = new SanPham { Id = 11, Ten = "Phụ kiện cũ", HienThi = true, IsDeleted = false };
            bundle.SanPhams.Setup(r => r.GetDetailByIdAsync(11, false)).ReturnsAsync(sp);
            bundle.SanPhams.Setup(r => r.HasDonHangAsync(11)).ReturnsAsync(false);
            bundle.GioHangs.Setup(r => r.HasSanPhamInAnyCartAsync(11)).ReturnsAsync(false);
            var service = new SanPhamService(bundle.Uow.Object);

            // Act
            await service.XoaAsync(11);

            // Assert
            Assert.True(sp.IsDeleted);
            Assert.False(sp.HienThi);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
            bundle.Uow.Verify(u => u.CommitTransaction(), Times.Once);
        }
    }
}
