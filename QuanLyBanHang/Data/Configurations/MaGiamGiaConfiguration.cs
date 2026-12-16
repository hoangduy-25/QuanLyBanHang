using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class MaGiamGiaConfiguration : IEntityTypeConfiguration<MaGiamGia>
    {
        public void Configure(EntityTypeBuilder<MaGiamGia> builder)
        {
            builder.ToTable("MaGiamGia", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Ma).IsRequired().HasMaxLength(50).IsUnicode(false);
            builder.Property(x => x.MoTa).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.Loai).IsRequired().HasMaxLength(20).IsUnicode(false);
            builder.Property(x => x.GiaTri).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.GiamToiDa).IsRequired(false).HasPrecision(18, 2);
            builder.Property(x => x.DonToiThieu).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.NgayBatDau).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.NgayKetThuc).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
            builder.Property(x => x.SoLuotToiDa).IsRequired();
            builder.Property(x => x.SoLuotDaDung).IsRequired();
            builder.Property(x => x.HienThi).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}
