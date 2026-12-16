using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class LichSuDonHangConfiguration : IEntityTypeConfiguration<LichSuDonHang>
    {
        public void Configure(EntityTypeBuilder<LichSuDonHang> builder)
        {
            builder.ToTable("LichSuDonHang", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(30).IsUnicode(false);
            builder.Property(x => x.ThoiDiem).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.GhiChu).IsRequired(false).HasMaxLength(500).IsUnicode(true);

            builder.HasOne(x => x.DonHang)
                .WithMany(d => d.LichSuDonHangs)
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.LichSuDonHangs)
                .HasForeignKey(x => x.TaiKhoanId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
