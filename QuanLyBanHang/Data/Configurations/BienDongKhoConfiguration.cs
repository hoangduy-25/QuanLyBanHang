using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class BienDongKhoConfiguration : IEntityTypeConfiguration<BienDongKho>
    {
        public void Configure(EntityTypeBuilder<BienDongKho> builder)
        {
            builder.ToTable("BienDongKho", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Loai).IsRequired().HasMaxLength(30).IsUnicode(false);
            builder.Property(x => x.SoLuongThayDoi).IsRequired();
            builder.Property(x => x.SoLuongTruoc).IsRequired();
            builder.Property(x => x.SoLuongSau).IsRequired();
            builder.Property(x => x.GiaNhap).IsRequired(false).HasPrecision(18, 2);
            builder.Property(x => x.NhaCungCap).IsRequired(false).HasMaxLength(200).IsUnicode(true);
            builder.Property(x => x.LyDo).IsRequired().HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.ThoiDiem).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);

            builder.HasOne(x => x.TonKho)
                .WithMany(tk => tk.BienDongKhos)
                .HasForeignKey(x => x.TonKhoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.BienDongKhos)
                .HasForeignKey(x => x.TaiKhoanId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DonHang)
                .WithMany(d => d.BienDongKhos)
                .HasForeignKey(x => x.DonHangId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
