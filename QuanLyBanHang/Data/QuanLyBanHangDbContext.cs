using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using QuanLyBanHang.Models.DTOs.BaoCao;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Models.Enums;

namespace QuanLyBanHang.Data
{
    /// <summary>
    /// DbContext kết nối SQL Server hoặc PostgreSQL bằng Entity Framework Core 8.
    /// Ánh xạ 21 bảng: 17 bảng nghiệp vụ trong SQL_QuanLyBanHang_DuLieuMau.sql + 4 bảng RBAC trong RBAC_Migration.sql.
    /// </summary>
    public class QuanLyBanHangDbContext : DbContext
    {
        public static string DefaultConnectionString { get; set; } =
            "Server=.\\SQLEXPRESS;Database=QuanLyBanHang;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;";

        public static bool DefaultUsePostgres { get; set; } = false;

        public QuanLyBanHangDbContext()
        {
        }

        public QuanLyBanHangDbContext(DbContextOptions<QuanLyBanHangDbContext> options)
            : base(options)
        {
        }

        // 21 DbSets tương ứng 17 bảng nghiệp vụ + 4 bảng RBAC
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<LichSuKhoaTaiKhoan> LichSuKhoaTaiKhoans { get; set; }
        public DbSet<DiaChiNhanHang> DiaChiNhanHangs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<TonKho> TonKhos { get; set; }
        public DbSet<BienDongKho> BienDongKhos { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public DbSet<YeuThichSanPham> YeuThichSanPhams { get; set; }
        public DbSet<MaGiamGia> MaGiamGias { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<LichSuDonHang> LichSuDonHangs { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<PhanHoiDanhGia> PhanHoiDanhGias { get; set; }
        public DbSet<ThichDanhGia> ThichDanhGias { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (DefaultUsePostgres)
                {
                    optionsBuilder.UseNpgsql(DefaultConnectionString);
                }
                else
                {
                    optionsBuilder.UseSqlServer(DefaultConnectionString);
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Đăng ký cấu hình Fluent API cho toàn bộ 21 bảng (17 bảng nghiệp vụ + 4 bảng RBAC)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuanLyBanHangDbContext).Assembly);

            bool isSqlServer = Database.IsSqlServer();
            bool isNpgsql = Database.IsNpgsql();

            if (!isSqlServer)
            {
                var dtoConverter = new ValueConverter<DateTimeOffset, DateTimeOffset>(
                    v => v.ToUniversalTime(),
                    v => v);
                var nullableDtoConverter = new ValueConverter<DateTimeOffset?, DateTimeOffset?>(
                    v => v.HasValue ? v.Value.ToUniversalTime() : (DateTimeOffset?)null,
                    v => v);

                foreach (var entityType in modelBuilder.Model.GetEntityTypes())
                {
                    entityType.SetSchema(null);

                    foreach (var property in entityType.GetProperties())
                    {
                        if (string.Equals(property.GetColumnType(), "datetimeoffset", StringComparison.OrdinalIgnoreCase))
                        {
                            property.SetColumnType(isNpgsql ? "timestamptz" : null);
                        }

                        if (isNpgsql)
                        {
                            if (property.ClrType == typeof(DateTimeOffset))
                                property.SetValueConverter(dtoConverter);
                            else if (property.ClrType == typeof(DateTimeOffset?))
                                property.SetValueConverter(nullableDtoConverter);
                        }

                        if (property.Name == "RowVersion" && property.ClrType == typeof(byte[]))
                        {
                            property.ValueGenerated = ValueGenerated.Never;
                            property.IsConcurrencyToken = false;
                            property.IsNullable = true;
                        }
                    }
                }

                if (isNpgsql)
                {
                    modelBuilder.Entity<DonHang>()
                        .Property(x => x.TongThanhToan)
                        .HasComputedColumnSql("\"TamTinh\" - \"TienGiam\"", stored: true);

                    modelBuilder.Entity<ChiTietDonHang>()
                        .Property(x => x.ThanhTien)
                        .HasComputedColumnSql("\"DonGia\" * \"SoLuong\"", stored: true);
                }
            }
        }

        /// <summary>
        /// Gọi Table-Valued Function dbo.fn_BaoCaoTongQuan(@TuNgay, @DenNgay) trên SQL Server,
        /// hoặc tính tương đương qua LINQ trên PostgreSQL / InMemory (UC-58).
        /// </summary>
        public BaoCaoTongQuanDTO LayBaoCaoTongQuan(DateTimeOffset? tuNgay, DateTimeOffset? denNgay)
        {
            if (Database.IsSqlServer())
            {
                var pTuNgay = new SqlParameter("@TuNgay", SqlDbType.DateTimeOffset)
                {
                    Value = (object)tuNgay ?? DBNull.Value
                };
                var pDenNgay = new SqlParameter("@DenNgay", SqlDbType.DateTimeOffset)
                {
                    Value = (object)denNgay ?? DBNull.Value
                };

                return Database.SqlQueryRaw<BaoCaoTongQuanDTO>(
                    "SELECT * FROM dbo.fn_BaoCaoTongQuan(@TuNgay, @DenNgay)",
                    pTuNgay, pDenNgay
                ).FirstOrDefault() ?? new BaoCaoTongQuanDTO();
            }

            var ordersQuery = DonHangs.AsNoTracking().AsQueryable();
            if (tuNgay.HasValue)
                ordersQuery = ordersQuery.Where(d => d.NgayDat >= tuNgay.Value);
            if (denNgay.HasValue)
                ordersQuery = ordersQuery.Where(d => d.NgayDat <= denNgay.Value);

            var orders = ordersQuery
                .Select(d => new { d.TrangThai, d.TongThanhToan })
                .ToList();

            var khachHangRole = VaiTro.KhachHang.ToString();
            var usersQuery = TaiKhoans.AsNoTracking().Where(t => t.VaiTro == khachHangRole);
            if (tuNgay.HasValue)
                usersQuery = usersQuery.Where(t => t.NgayTao >= tuNgay.Value);
            if (denNgay.HasValue)
                usersQuery = usersQuery.Where(t => t.NgayTao <= denNgay.Value);

            var lowStockCount = TonKhos.AsNoTracking()
                .Count(tk => !tk.SanPham.IsDeleted && tk.SoLuongTon <= tk.NguongToiThieu);

            return new BaoCaoTongQuanDTO
            {
                TongDoanhThu = orders.Where(o => o.TrangThai == TrangThaiDonHang.HoanThanh.ToString()).Sum(o => o.TongThanhToan),
                TongDonHang = orders.Count,
                DonChoXacNhan = orders.Count(o => o.TrangThai == TrangThaiDonHang.ChoXacNhan.ToString()),
                DonDaXacNhan = orders.Count(o => o.TrangThai == TrangThaiDonHang.DaXacNhan.ToString()),
                DonDangChuanBi = orders.Count(o => o.TrangThai == TrangThaiDonHang.DangChuanBi.ToString()),
                DonDangGiao = orders.Count(o => o.TrangThai == TrangThaiDonHang.DangGiao.ToString()),
                DonHoanThanh = orders.Count(o => o.TrangThai == TrangThaiDonHang.HoanThanh.ToString()),
                DonDaHuy = orders.Count(o => o.TrangThai == TrangThaiDonHang.DaHuy.ToString()),
                TongKhachHangMoi = usersQuery.LongCount(),
                SoSanPhamSapHetHang = lowStockCount
            };
        }
    }
}
