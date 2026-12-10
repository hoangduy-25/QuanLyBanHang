using System.Threading.Tasks;
using Moq;
using QuanLyBanHang.Models.DTOs.DiaChi;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Services.Exceptions;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Tests.TestHelpers;
using Xunit;

namespace QuanLyBanHang.Tests.Services
{
    public class DiaChiServiceTests
    {
        [Fact]
        public async Task ThemDiaChi_VuotQua5DiaChi_NemBadRequestVaKhongLuu()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DiaChis.Setup(r => r.CountByTaiKhoanAsync(4)).ReturnsAsync(5);
            var service = new DiaChiService(bundle.Uow.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
                service.ThemDiaChiAsync(4, new TaoSuaDiaChiRequest
                {
                    TenNguoiNhan = "Nguyễn Văn A",
                    SoDienThoai = "0912345678",
                    TinhThanh = "Thành phố Hà Nội",
                    QuanHuyen = "Huyện Đông Anh",
                    PhuongXa = "Xã Cổ Loa",
                    DiaChiCuThe = "Thôn Chợ"
                }));

            Assert.Contains("5", ex.Message);
            bundle.DiaChis.Verify(r => r.Add(It.IsAny<DiaChiNhanHang>()), Times.Never);
            bundle.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task ThemDiaChi_NgoaiThanhPhoHaNoi_NemBadRequestVaKhongLuu()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DiaChis.Setup(r => r.CountByTaiKhoanAsync(4)).ReturnsAsync(1);
            var service = new DiaChiService(bundle.Uow.Object);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
                service.ThemDiaChiAsync(4, new TaoSuaDiaChiRequest
                {
                    TenNguoiNhan = "Nguyễn Văn B",
                    SoDienThoai = "0912345678",
                    TinhThanh = "TP. Hồ Chí Minh",
                    QuanHuyen = "Quận 1",
                    PhuongXa = "Phường Bến Nghé",
                    DiaChiCuThe = "Số 10 Lê Lợi"
                }));

            Assert.Contains("Thành phố Hà Nội", ex.Message);
            bundle.DiaChis.Verify(r => r.Add(It.IsAny<DiaChiNhanHang>()), Times.Never);
        }

        [Fact]
        public async Task ThemDiaChi_NhapHaNoi_ChuanHoaThanhThanhPhoHaNoiVaLuu()
        {
            // Arrange
            var bundle = new MockUnitOfWorkBundle();
            bundle.DiaChis.Setup(r => r.CountByTaiKhoanAsync(4)).ReturnsAsync(0);
            DiaChiNhanHang savedEntity = null;
            bundle.DiaChis.Setup(r => r.Add(It.IsAny<DiaChiNhanHang>()))
                .Callback<DiaChiNhanHang>(e => savedEntity = e);
            var service = new DiaChiService(bundle.Uow.Object);

            // Act
            var res = await service.ThemDiaChiAsync(4, new TaoSuaDiaChiRequest
            {
                TenNguoiNhan = "Phạm Đức Huy",
                SoDienThoai = "+84 912 345 671",
                TinhThanh = "Hà Nội",
                QuanHuyen = "Huyện Gia Lâm",
                PhuongXa = "Xã Bát Tràng",
                DiaChiCuThe = "Xóm 3",
                MacDinh = false
            });

            // Assert
            Assert.NotNull(savedEntity);
            Assert.Equal("Thành phố Hà Nội", res.TinhThanh);
            Assert.True(res.MacDinh); // Địa chỉ đầu tiên tự động là mặc định
            bundle.Uow.Verify(u => u.CommitTransaction(), Times.Once);
        }
    }
}
