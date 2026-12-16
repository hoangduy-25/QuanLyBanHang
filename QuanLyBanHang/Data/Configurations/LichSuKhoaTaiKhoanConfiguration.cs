using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class LichSuKhoaTaiKhoanConfiguration : IEntityTypeConfiguration<LichSuKhoaTaiKhoan>
    {
        public void Configure(EntityTypeBuilder<LichSuKhoaTaiKhoan> builder)
        {
            builder.ToTable("LichSuKhoaTaiKhoan", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.TrangThaiMoi).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.LyDo).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.ThoiDiem).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.LichSuBiKhoas)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.QuanLy)
                .WithMany(t => t.LichSuThucHienKhoas)
                .HasForeignKey(x => x.QuanLyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
