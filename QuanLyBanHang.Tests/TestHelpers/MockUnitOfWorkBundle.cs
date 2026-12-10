using Moq;
using QuanLyBanHang.Repositories.Interfaces;

namespace QuanLyBanHang.Tests.TestHelpers
{
    internal sealed class MockUnitOfWorkBundle
    {
        public Mock<IUnitOfWork> Uow { get; } = new Mock<IUnitOfWork>();
        public Mock<ITaiKhoanRepository> TaiKhoans { get; } = new Mock<ITaiKhoanRepository>();
        public Mock<IDiaChiRepository> DiaChis { get; } = new Mock<IDiaChiRepository>();
        public Mock<IDanhMucRepository> DanhMucs { get; } = new Mock<IDanhMucRepository>();
        public Mock<ISanPhamRepository> SanPhams { get; } = new Mock<ISanPhamRepository>();
        public Mock<IKhoRepository> Khos { get; } = new Mock<IKhoRepository>();
        public Mock<IGioHangRepository> GioHangs { get; } = new Mock<IGioHangRepository>();
        public Mock<IDonHangRepository> DonHangs { get; } = new Mock<IDonHangRepository>();
        public Mock<IMaGiamGiaRepository> MaGiamGias { get; } = new Mock<IMaGiamGiaRepository>();
        public Mock<IDanhGiaRepository> DanhGias { get; } = new Mock<IDanhGiaRepository>();
        public Mock<IBaoCaoRepository> BaoCaos { get; } = new Mock<IBaoCaoRepository>();

        public MockUnitOfWorkBundle()
        {
            Uow.SetupGet(u => u.TaiKhoans).Returns(TaiKhoans.Object);
            Uow.SetupGet(u => u.DiaChis).Returns(DiaChis.Object);
            Uow.SetupGet(u => u.DanhMucs).Returns(DanhMucs.Object);
            Uow.SetupGet(u => u.SanPhams).Returns(SanPhams.Object);
            Uow.SetupGet(u => u.Khos).Returns(Khos.Object);
            Uow.SetupGet(u => u.GioHangs).Returns(GioHangs.Object);
            Uow.SetupGet(u => u.DonHangs).Returns(DonHangs.Object);
            Uow.SetupGet(u => u.MaGiamGias).Returns(MaGiamGias.Object);
            Uow.SetupGet(u => u.DanhGias).Returns(DanhGias.Object);
            Uow.SetupGet(u => u.BaoCaos).Returns(BaoCaos.Object);
            Uow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
        }
    }
}
