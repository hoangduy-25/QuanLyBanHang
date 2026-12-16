using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class ThichDanhGiaConfiguration : IEntityTypeConfiguration<ThichDanhGia>
    {
        public void Configure(EntityTypeBuilder<ThichDanhGia> builder)
        {
            builder.ToTable("ThichDanhGia", "dbo");
            builder.HasKey(x => new { x.TaiKhoanId, x.DanhGiaId });

            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.ThichDanhGias)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DanhGia)
                .WithMany(dg => dg.ThichDanhGias)
                .HasForeignKey(x => x.DanhGiaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
