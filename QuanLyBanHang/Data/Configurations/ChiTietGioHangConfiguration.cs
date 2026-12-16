using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class ChiTietGioHangConfiguration : IEntityTypeConfiguration<ChiTietGioHang>
    {
        public void Configure(EntityTypeBuilder<ChiTietGioHang> builder)
        {
            builder.ToTable("ChiTietGioHang", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.GioHangId).IsRequired();
            builder.Property(x => x.SanPhamId).IsRequired();
            builder.HasIndex(x => new { x.GioHangId, x.SanPhamId })
                .IsUnique()
                .HasDatabaseName("UQ_ChiTietGioHang_GioHang_SanPham");

            builder.Property(x => x.SoLuong).IsRequired();
            builder.Property(x => x.DonGiaLucThem).IsRequired().HasPrecision(18, 2);

            builder.HasOne(x => x.GioHang)
                .WithMany(g => g.ChiTietGioHangs)
                .HasForeignKey(x => x.GioHangId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SanPham)
                .WithMany(s => s.ChiTietGioHangs)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
