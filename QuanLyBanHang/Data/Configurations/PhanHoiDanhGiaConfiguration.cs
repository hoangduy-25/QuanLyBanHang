using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class PhanHoiDanhGiaConfiguration : IEntityTypeConfiguration<PhanHoiDanhGia>
    {
        public void Configure(EntityTypeBuilder<PhanHoiDanhGia> builder)
        {
            builder.ToTable("PhanHoiDanhGia", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.DanhGiaId).IsRequired();
            builder.HasIndex(x => x.DanhGiaId).IsUnique().HasDatabaseName("UQ_PhanHoiDanhGia_DanhGia");
            builder.Property(x => x.NoiDung).IsRequired().HasMaxLength(2000).IsUnicode(true);
            builder.Property(x => x.IsDeleted).IsRequired();
            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.NgayCapNhat).IsRequired(false).HasColumnType("datetimeoffset").HasPrecision(0);

            builder.HasOne(x => x.DanhGia)
                .WithMany(dg => dg.PhanHoiDanhGias)
                .HasForeignKey(x => x.DanhGiaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.PhanHoiDanhGias)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
