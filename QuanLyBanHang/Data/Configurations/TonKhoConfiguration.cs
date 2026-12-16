using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class TonKhoConfiguration : IEntityTypeConfiguration<TonKho>
    {
        public void Configure(EntityTypeBuilder<TonKho> builder)
        {
            builder.ToTable("TonKho", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.SanPhamId).IsRequired();
            builder.HasIndex(x => x.SanPhamId).IsUnique().HasDatabaseName("UQ_TonKho_SanPham");

            builder.Property(x => x.SoLuongTon).IsRequired();
            builder.Property(x => x.NguongToiThieu).IsRequired();
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.SanPham)
                .WithMany(s => s.TonKhos)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
