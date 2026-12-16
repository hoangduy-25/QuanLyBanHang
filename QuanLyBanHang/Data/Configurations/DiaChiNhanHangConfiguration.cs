using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class DiaChiNhanHangConfiguration : IEntityTypeConfiguration<DiaChiNhanHang>
    {
        public void Configure(EntityTypeBuilder<DiaChiNhanHang> builder)
        {
            builder.ToTable("DiaChiNhanHang", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.TenNguoiNhan).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.TinhThanh).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(x => x.QuanHuyen).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(x => x.PhuongXa).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(x => x.DiaChiCuThe).IsRequired().HasMaxLength(300).IsUnicode(true);
            builder.Property(x => x.MacDinh).IsRequired();

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.DiaChiNhanHangs)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
