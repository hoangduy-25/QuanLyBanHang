using QuanLyBanHang.Services.Helpers;
using Xunit;

namespace QuanLyBanHang.Tests.Helpers
{
    public class PasswordHasherTests
    {
        [Theory]
        [InlineData("MatKhau123", true)]
        [InlineData("Abcdefg1", true)]
        [InlineData("short1A", false)]
        [InlineData("khongcochuhoa1", false)]
        [InlineData("KHONGCOCHUTHUONG1", false)]
        [InlineData("KhongCoChuSo", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsStrongPassword_NhieuBoDuLieu_TraVeKetQuaDung(string password, bool expected)
        {
            // Arrange & Act
            var result = PasswordHasher.IsStrongPassword(password);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void HashVaVerify_MatKhauDung_TraVeTrue()
        {
            // Arrange
            const string raw = "Secret@2026";
            var hash = PasswordHasher.Hash(raw);

            // Act
            var isMatch = PasswordHasher.Verify(raw, hash);
            var isWrong = PasswordHasher.Verify("Wrong@2026", hash);

            // Assert
            Assert.True(isMatch);
            Assert.False(isWrong);
        }

        [Fact]
        public void VerifySecurityAnswer_KhongPhanBietHoaThuongVaKhoangTrang_TraVeTrue()
        {
            // Arrange
            var hash = PasswordHasher.HashSecurityAnswer("Phở Bò");

            // Act
            var result = PasswordHasher.VerifySecurityAnswer("  phở bò ", hash);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("+84 912-345-678", "0912345678")]
        [InlineData("84912345678", "0912345678")]
        [InlineData(" 0912 345 678 ", "0912345678")]
        public void NormalizePhone_DinhDangVietNam_ChuanHoaVeDauKhong(string input, string expected)
        {
            // Arrange & Act
            var normalized = PasswordHasher.NormalizePhone(input);

            // Assert
            Assert.Equal(expected, normalized);
        }
    }
}
