using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class SanPhamConfiguration : IEntityTypeConfiguration<SanPham>
    {
        public void Configure(EntityTypeBuilder<SanPham> builder)
        {
            builder.ToTable("SanPham", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.MaSanPham).IsRequired().HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.Ten).IsRequired().HasMaxLength(200).IsUnicode(true);
            builder.Property(x => x.MoTa).IsRequired().HasMaxLength(2000).IsUnicode(true);
            builder.Property(x => x.HinhAnh).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.GiaBan).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.GiaNhap).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.HienThi).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();
            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);

            builder.HasOne(x => x.DanhMuc)
                .WithMany(d => d.SanPhams)
                .HasForeignKey(x => x.DanhMucId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
