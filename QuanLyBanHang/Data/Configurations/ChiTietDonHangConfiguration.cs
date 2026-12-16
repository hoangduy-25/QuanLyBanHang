using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class ChiTietDonHangConfiguration : IEntityTypeConfiguration<ChiTietDonHang>
    {
        public void Configure(EntityTypeBuilder<ChiTietDonHang> builder)
        {
            builder.ToTable("ChiTietDonHang", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.DonHangId).IsRequired();
            builder.Property(x => x.SanPhamId).IsRequired();
            builder.HasIndex(x => new { x.DonHangId, x.SanPhamId })
                .IsUnique()
                .HasDatabaseName("UQ_ChiTietDonHang_DonHang_SanPham");

            builder.Property(x => x.DonGia).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.SoLuong).IsRequired();
            builder.Property(x => x.ThanhTien)
                .HasPrecision(18, 2)
                .ValueGeneratedOnAddOrUpdate();

            builder.HasOne(x => x.DonHang)
                .WithMany(d => d.ChiTietDonHangs)
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SanPham)
                .WithMany(s => s.ChiTietDonHangs)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
