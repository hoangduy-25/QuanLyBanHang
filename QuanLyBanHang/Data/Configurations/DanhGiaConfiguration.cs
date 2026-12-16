using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class DanhGiaConfiguration : IEntityTypeConfiguration<DanhGia>
    {
        public void Configure(EntityTypeBuilder<DanhGia> builder)
        {
            builder.ToTable("DanhGia", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.SoSao).IsRequired();
            builder.Property(x => x.NoiDung).IsRequired().HasMaxLength(2000).IsUnicode(true);
            builder.Property(x => x.HinhAnh).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.DaChinhSua).IsRequired();
            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.NgayCapNhat).IsRequired(false).HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.LyDoXoa).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.IsDeleted).IsRequired();

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.DanhGias)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SanPham)
                .WithMany(s => s.DanhGias)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DonHang)
                .WithMany(d => d.DanhGias)
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
