using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class DanhMucConfiguration : IEntityTypeConfiguration<DanhMuc>
    {
        public void Configure(EntityTypeBuilder<DanhMuc> builder)
        {
            builder.ToTable("DanhMuc", "dbo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Ten).IsRequired().HasMaxLength(150).IsUnicode(true);
            builder.Property(x => x.MoTa).IsRequired(false).HasMaxLength(1000).IsUnicode(true);
            builder.Property(x => x.HinhAnh).IsRequired(false).HasMaxLength(500).IsUnicode(true);
            builder.Property(x => x.HienThi).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();
            builder.Property(x => x.NgayTao).IsRequired().HasColumnType("datetimeoffset").HasPrecision(0);
        }
    }
}
