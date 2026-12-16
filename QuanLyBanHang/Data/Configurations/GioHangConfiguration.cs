using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class GioHangConfiguration : IEntityTypeConfiguration<GioHang>
    {
        public void Configure(EntityTypeBuilder<GioHang> builder)
        {
            builder.ToTable("GioHang", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.TaiKhoanId).IsRequired();
            builder.HasIndex(x => x.TaiKhoanId).IsUnique().HasDatabaseName("UQ_GioHang_TaiKhoan");

            builder.HasOne(x => x.TaiKhoan)
                .WithMany(t => t.GioHangs)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
