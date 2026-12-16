using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class DonHangConfiguration : IEntityTypeConfiguration<DonHang>
    {
        public void Configure(EntityTypeBuilder<DonHang> builder)
        {
            builder.ToTable("DonHang", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.MaDon).IsRequired().HasMaxLength(50).IsUnicode(false);
            builder.HasIndex(x => x.MaDon).IsUnique().HasDatabaseName("UQ_DonHang_MaDon");

            builder.Property(x => x.NgayDat).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(30).IsUnicode(false);
            builder.Property(x => x.PhuongThucThanhToan).IsRequired().HasMaxLength(30).IsUnicode(false);
            builder.Property(x => x.DaThanhToan).IsRequired();
            builder.Property(x => x.TenNguoiNhan).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(x => x.SoDienThoaiNhan).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.DiaChiGiaoHang).IsRequired().HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.TamTinh).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.TienGiam).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.TongThanhToan)
                .HasPrecision(18, 2)
                .ValueGeneratedOnAddOrUpdate();
            builder.Property(x => x.LyDoHuy).IsRequired(false).HasMaxLength(500).IsUnicode(true);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.DonHangs)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MaGiamGia)
                .WithMany(m => m.DonHangs)
                .HasForeignKey(x => x.MaGiamGiaId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
