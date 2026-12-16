using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class TaiKhoanConfiguration : IEntityTypeConfiguration<TaiKhoan>
    {
        public void Configure(EntityTypeBuilder<TaiKhoan> builder)
        {
            builder.ToTable("TaiKhoan", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.HoTen).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(254).IsUnicode(false);
            builder.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UQ_TaiKhoan_Email");

            builder.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.HasIndex(x => x.SoDienThoai).IsUnique().HasDatabaseName("UQ_TaiKhoan_SoDienThoai");

            builder.Property(x => x.MatKhauHash).IsRequired().HasMaxLength(255).IsUnicode(true);
            builder.Property(x => x.VaiTro).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.NgaySinh).IsRequired(false).HasColumnType("date");
            builder.Property(x => x.GioiTinh).IsRequired(false).HasMaxLength(10).IsUnicode(true);
            builder.Property(x => x.AnhDaiDien).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.CauHoiBaoMat).IsRequired(false).HasMaxLength(255).IsUnicode(true);
            builder.Property(x => x.CauTraLoiHash).IsRequired(false).HasMaxLength(255).IsUnicode(true);
            builder.Property(x => x.LyDoKhoa).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.SoLanDangNhapSai).IsRequired();
            builder.Property(x => x.KhoaTamDen).IsRequired(false).HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.SoLanSaiBaoMat).IsRequired();
            builder.Property(x => x.KhoaBaoMatDen).IsRequired(false).HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.TokenVersion).IsRequired();
            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
        }
    }
}
