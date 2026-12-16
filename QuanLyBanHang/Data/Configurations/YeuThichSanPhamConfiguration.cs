using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class YeuThichSanPhamConfiguration : IEntityTypeConfiguration<YeuThichSanPham>
    {
        public void Configure(EntityTypeBuilder<YeuThichSanPham> builder)
        {
            builder.ToTable("YeuThichSanPham", "dbo");
            builder.HasKey(x => new { x.TaiKhoanId, x.SanPhamId });

            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.YeuThichSanPhams)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SanPham)
                .WithMany(s => s.YeuThichSanPhams)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
