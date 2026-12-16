using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data
{
    public static class DatabaseStartupHelper
    {
        public static (string ConnectionString, bool UsePostgres) ResolveConnection(IConfiguration configuration)
        {
            var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL")
                ?? configuration["DATABASE_URL"];

            var provider = Environment.GetEnvironmentVariable("DatabaseProvider")
                ?? configuration["DatabaseProvider"]
                ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(databaseUrl)
                && (databaseUrl.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
                    || databaseUrl.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)))
            {
                return (ConvertPostgresUriToConnectionString(databaseUrl), true);
            }

            var connStr = configuration.GetConnectionString("QuanLyBanHangConnection")
                ?? QuanLyBanHangDbContext.DefaultConnectionString;

            if (connStr.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
                || connStr.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            {
                return (ConvertPostgresUriToConnectionString(connStr), true);
            }

            bool usePostgres = string.Equals(provider.Trim(), "Postgres", StringComparison.OrdinalIgnoreCase)
                || string.Equals(provider.Trim(), "PostgreSQL", StringComparison.OrdinalIgnoreCase)
                || string.Equals(provider.Trim(), "Npgsql", StringComparison.OrdinalIgnoreCase);

            return (connStr, usePostgres);
        }

        public static string ConvertPostgresUriToConnectionString(string uriString)
        {
            var uri = new Uri(uriString);
            var userInfo = uri.UserInfo.Split(':');
            var username = Uri.UnescapeDataString(userInfo[0]);
            var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
            var database = uri.AbsolutePath.TrimStart('/');
            var port = uri.Port > 0 ? uri.Port : 5432;
            var isLocal = string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase)
                || string.Equals(uri.Host, "127.0.0.1", StringComparison.OrdinalIgnoreCase);

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = port,
                Database = database,
                Username = username,
                Password = password,
                SslMode = isLocal ? SslMode.Prefer : SslMode.Require
            };
            return builder.ConnectionString;
        }

        public static async Task InitializeIfPostgresAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<QuanLyBanHangDbContext>();

            if (!db.Database.IsNpgsql())
                return;

            await db.Database.EnsureCreatedAsync();

            if (!await db.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role { Name = "KhachHang", Description = "Khách hàng mua sắm trực tuyến (Least Privilege)" },
                    new Role { Name = "NhanVien", Description = "Nhân viên xử lý đơn hàng & phản hồi đánh giá" },
                    new Role { Name = "QuanLy", Description = "Quản lý cửa hàng toàn quyền danh mục, kho, mã giảm giá, báo cáo, RBAC" }
                };
                db.Roles.AddRange(roles);

                var permissions = RbacPermissionCatalog.GetAllPermissionCodes()
                    .Select(code => new Permission { Code = code, Description = code })
                    .ToList();
                db.Permissions.AddRange(permissions);
                await db.SaveChangesAsync();

                var roleMap = roles.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);
                var permMap = permissions.ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase);

                foreach (var kv in RbacPermissionCatalog.GetDefaultRoleMatrix())
                {
                    if (!roleMap.TryGetValue(kv.Key, out var role))
                        continue;

                    foreach (var code in kv.Value)
                    {
                        if (permMap.TryGetValue(code, out var perm))
                        {
                            db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = perm.Id });
                        }
                    }
                }
                await db.SaveChangesAsync();
            }

            if (await db.TaiKhoans.AnyAsync())
                return;

            var now = DateTimeOffset.UtcNow;
            const string adminHash = "100000.SENTaG9wU2FsdEFkbWluMQ==.KfUDghJzu0QQzKwp90m/FrafnW91ZEgUXL/KeMNeST4=";
            const string userHash = "100000.SENTaG9wU2FsdFVzZXIwMQ==.Jnt3SIjVQ0tALkfTYVHWRol/G3qD6A2EyPU2guk6kcY=";
            const string answerHash = "100000.SENTaG9wU2FsdEFuczAwMQ==.neY+YxMAHEvuwFfGWHwr27lmGzAC+05/jMogJR4HZAo=";

            var accounts = new List<TaiKhoan>
            {
                new TaiKhoan { HoTen = "Nguyễn Minh Quân", Email = "admin@techshop.vn", SoDienThoai = "0901000001", MatKhauHash = adminHash, VaiTro = "QuanLy", TrangThai = "HoatDong", NgaySinh = new DateTime(1990, 5, 15), GioiTinh = "Nam", AnhDaiDien = "/images/avatars/avatar-admin.jpg", CauHoiBaoMat = "Tên trường cấp 3 của bạn?", CauTraLoiHash = answerHash, NgayTao = now.AddDays(-90) },
                new TaiKhoan { HoTen = "Trần Thị Lan Anh", Email = "lananh.nv@techshop.vn", SoDienThoai = "0901000002", MatKhauHash = adminHash, VaiTro = "NhanVien", TrangThai = "HoatDong", NgaySinh = new DateTime(1996, 8, 20), GioiTinh = "Nu", AnhDaiDien = "/images/avatars/avatar-nv-lananh.jpg", CauHoiBaoMat = "Tên thú cưng đầu tiên?", CauTraLoiHash = answerHash, NgayTao = now.AddDays(-60) },
                new TaiKhoan { HoTen = "Lê Hoàng Nam", Email = "hoangnam.nv@techshop.vn", SoDienThoai = "0901000003", MatKhauHash = adminHash, VaiTro = "NhanVien", TrangThai = "HoatDong", NgaySinh = new DateTime(1998, 2, 10), GioiTinh = "Nam", AnhDaiDien = "/images/avatars/avatar-nv-hoangnam.jpg", NgayTao = now.AddDays(-45) },
                new TaiKhoan { HoTen = "Phạm Đức Huy", Email = "duchuy.pham@gmail.com", SoDienThoai = "0912345671", MatKhauHash = userHash, VaiTro = "KhachHang", TrangThai = "HoatDong", NgaySinh = new DateTime(1999, 11, 12), GioiTinh = "Nam", AnhDaiDien = "/images/avatars/avatar-kh-duchuy.jpg", CauHoiBaoMat = "Món ăn yêu thích?", CauTraLoiHash = answerHash, NgayTao = now.AddDays(-25) },
                new TaiKhoan { HoTen = "Vũ Thu Trang", Email = "thutrang.vu@gmail.com", SoDienThoai = "0912345672", MatKhauHash = userHash, VaiTro = "KhachHang", TrangThai = "HoatDong", NgaySinh = new DateTime(2001, 4, 5), GioiTinh = "Nu", AnhDaiDien = "/images/avatars/avatar-kh-thutrang.jpg", SoLanDangNhapSai = 1, NgayTao = now.AddDays(-18) },
                new TaiKhoan { HoTen = "Đặng Quốc Bảo", Email = "quocbao.dang@gmail.com", SoDienThoai = "0912345673", MatKhauHash = userHash, VaiTro = "KhachHang", TrangThai = "HoatDong", NgaySinh = new DateTime(1995, 9, 28), GioiTinh = "Khac", AnhDaiDien = "/images/avatars/avatar-kh-quocbao.jpg", NgayTao = now.AddDays(-5) },
                new TaiKhoan { HoTen = "Hoàng Văn Spam", Email = "spam.user@gmail.com", SoDienThoai = "0912345679", MatKhauHash = userHash, VaiTro = "KhachHang", TrangThai = "BiKhoa", NgaySinh = new DateTime(2000, 1, 1), GioiTinh = "Nam", LyDoKhoa = "Đặt đơn ảo nhiều lần không nhận hàng", SoLanDangNhapSai = 5, KhoaTamDen = now.AddHours(2), NgayTao = now.AddDays(-20) }
            };
            db.TaiKhoans.AddRange(accounts);
            await db.SaveChangesAsync();

            var dbRoles = await db.Roles.ToDictionaryAsync(r => r.Name, StringComparer.OrdinalIgnoreCase);
            foreach (var acc in accounts)
            {
                if (dbRoles.TryGetValue(acc.VaiTro, out var r))
                {
                    db.UserRoles.Add(new UserRole { TaiKhoanId = acc.Id, RoleId = r.Id });
                }
            }

            db.DiaChiNhanHangs.AddRange(new[]
            {
                new DiaChiNhanHang { TaiKhoanId = accounts[3].Id, TenNguoiNhan = "Phạm Đức Huy", SoDienThoai = "0912345671", TinhThanh = "Thành phố Hà Nội", QuanHuyen = "Quận Cầu Giấy", PhuongXa = "Phường Dịch Vọng", DiaChiCuThe = "Số 15 Ngõ 68 Cầu Giấy", MacDinh = true },
                new DiaChiNhanHang { TaiKhoanId = accounts[3].Id, TenNguoiNhan = "Phạm Đức Huy (VP)", SoDienThoai = "0912345671", TinhThanh = "Thành phố Hà Nội", QuanHuyen = "Quận Nam Từ Liêm", PhuongXa = "Phường Mỹ Đình 2", DiaChiCuThe = "Tòa nhà Keangnam Landmark 72", MacDinh = false },
                new DiaChiNhanHang { TaiKhoanId = accounts[4].Id, TenNguoiNhan = "Vũ Thu Trang", SoDienThoai = "0912345672", TinhThanh = "Thành phố Hà Nội", QuanHuyen = "Quận Hoàn Kiếm", PhuongXa = "Phường Tràng Tiền", DiaChiCuThe = "Số 42 Hai Bà Trưng", MacDinh = true },
                new DiaChiNhanHang { TaiKhoanId = accounts[5].Id, TenNguoiNhan = "Đặng Quốc Bảo", SoDienThoai = "0912345673", TinhThanh = "Thành phố Hà Nội", QuanHuyen = "Quận Hai Bà Trưng", PhuongXa = "Phường Bách Khoa", DiaChiCuThe = "Số 108 Tạ Quang Bửu", MacDinh = true }
            });

            var cats = new List<DanhMuc>
            {
                new DanhMuc { Ten = "Điện thoại thông minh", MoTa = "Smartphone chính hãng Apple, Samsung, Xiaomi", HinhAnh = "/images/categories/cat-dien-thoai.png", HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-80) },
                new DanhMuc { Ten = "Laptop & Máy tính", MoTa = "Laptop văn phòng, lập trình và đồ họa", HinhAnh = "/images/categories/cat-laptop.png", HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-80) },
                new DanhMuc { Ten = "Thiết bị âm thanh", MoTa = "Tai nghe True Wireless, loa Bluetooth", HinhAnh = "/images/categories/cat-am-thanh.png", HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-75) },
                new DanhMuc { Ten = "Phụ kiện công nghệ", MoTa = "Chuột, bàn phím, củ sạc nhanh GaN", HinhAnh = "/images/categories/cat-phu-kien.png", HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-75) },
                new DanhMuc { Ten = "Máy ảnh cũ (Ngừng KD)", MoTa = "Danh mục đã ngừng kinh doanh", HinhAnh = null, HienThi = false, IsDeleted = true, NgayTao = now.AddDays(-90) }
            };
            db.DanhMucs.AddRange(cats);
            await db.SaveChangesAsync();

            var products = new List<SanPham>
            {
                new SanPham { DanhMucId = cats[0].Id, MaSanPham = "SP001", Ten = "iPhone 16 Pro Max 256GB", MoTa = "Chip A18 Pro, khung Titan, màn hình 6.9 inch 120Hz", HinhAnh = "/images/products/iphone-16-pro-max.jpg", GiaBan = 32990000, GiaNhap = 28500000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-60) },
                new SanPham { DanhMucId = cats[0].Id, MaSanPham = "SP002", Ten = "Samsung Galaxy S25 Ultra 256GB", MoTa = "Camera 200MP, bút S-Pen tích hợp, Galaxy AI", HinhAnh = "/images/products/samsung-s25-ultra.jpg", GiaBan = 29990000, GiaNhap = 25000000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-55) },
                new SanPham { DanhMucId = cats[1].Id, MaSanPham = "SP003", Ten = "MacBook Air 13 inch M3 16GB/512GB", MoTa = "Siêu mỏng nhẹ, pin 18 tiếng, màn hình Liquid Retina", HinhAnh = "/images/products/macbook-air-m3.jpg", GiaBan = 28500000, GiaNhap = 24500000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-50) },
                new SanPham { DanhMucId = cats[1].Id, MaSanPham = "SP004", Ten = "Lenovo ThinkPad X1 Carbon Gen 12", MoTa = "Intel Core Ultra 7, RAM 16GB, chuẩn bền quân đội", HinhAnh = "/images/products/thinkpad-x1-carbon.jpg", GiaBan = 35000000, GiaNhap = 30000000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-45) },
                new SanPham { DanhMucId = cats[2].Id, MaSanPham = "SP005", Ten = "AirPods 4 chống ồn chủ động ANC", MoTa = "Chip H2, chống ồn chủ động, hộp sạc USB-C", HinhAnh = "/images/products/airpods-4-anc.png", GiaBan = 4500000, GiaNhap = 3600000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-40) },
                new SanPham { DanhMucId = cats[3].Id, MaSanPham = "SP006", Ten = "Chuột Logitech MX Master 3S", MoTa = "Cảm biến 8000 DPI, cuộn điện từ MagSpeed, click êm", HinhAnh = "/images/products/logitech-mx-master-3s.webp", GiaBan = 2400000, GiaNhap = 1900000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-35) },
                new SanPham { DanhMucId = cats[3].Id, MaSanPham = "SP007", Ten = "Củ sạc nhanh Anker GaN 65W 3 cổng", MoTa = "Công nghệ GaN II nhỏ gọn, hỗ trợ PD 3.0 sạc laptop", HinhAnh = "/images/products/anker-gan-65w.jpg", GiaBan = 950000, GiaNhap = 650000, HienThi = true, IsDeleted = false, NgayTao = now.AddDays(-30) },
                new SanPham { DanhMucId = cats[0].Id, MaSanPham = "SP008", Ten = "iPhone 11 64GB (Ngừng sản xuất)", MoTa = "Sản phẩm đã ngừng kinh doanh", HinhAnh = null, GiaBan = 10000000, GiaNhap = 8000000, HienThi = false, IsDeleted = true, NgayTao = now.AddDays(-80) }
            };
            db.SanPhams.AddRange(products);
            await db.SaveChangesAsync();

            db.TonKhos.AddRange(new[]
            {
                new TonKho { SanPhamId = products[0].Id, SoLuongTon = 18, NguongToiThieu = 5 },
                new TonKho { SanPhamId = products[1].Id, SoLuongTon = 14, NguongToiThieu = 5 },
                new TonKho { SanPhamId = products[2].Id, SoLuongTon = 10, NguongToiThieu = 3 },
                new TonKho { SanPhamId = products[3].Id, SoLuongTon = 2, NguongToiThieu = 3 },
                new TonKho { SanPhamId = products[4].Id, SoLuongTon = 25, NguongToiThieu = 8 },
                new TonKho { SanPhamId = products[5].Id, SoLuongTon = 30, NguongToiThieu = 10 },
                new TonKho { SanPhamId = products[6].Id, SoLuongTon = 4, NguongToiThieu = 10 }
            });

            var vouchers = new List<MaGiamGia>
            {
                new MaGiamGia { Ma = "KM001", MoTa = "Giảm 10% tối đa 1.500.000đ cho đơn từ 5.000.000đ", Loai = "PhanTram", GiaTri = 10, GiamToiDa = 1500000, DonToiThieu = 5000000, NgayBatDau = now.AddDays(-30), NgayKetThuc = now.AddDays(30), SoLuotToiDa = 100, SoLuotDaDung = 2, HienThi = true, IsDeleted = false },
                new MaGiamGia { Ma = "KM002", MoTa = "Giảm trực tiếp 500.000đ cho đơn từ 10.000.000đ", Loai = "SoTien", GiaTri = 500000, GiamToiDa = null, DonToiThieu = 10000000, NgayBatDau = now.AddDays(-20), NgayKetThuc = now.AddDays(40), SoLuotToiDa = 50, SoLuotDaDung = 1, HienThi = true, IsDeleted = false },
                new MaGiamGia { Ma = "KM003", MoTa = "Mã khuyến mãi sự kiện cũ đã hết hạn", Loai = "SoTien", GiaTri = 200000, GiamToiDa = null, DonToiThieu = 2000000, NgayBatDau = now.AddDays(-90), NgayKetThuc = now.AddDays(-31), SoLuotToiDa = 200, SoLuotDaDung = 150, HienThi = false, IsDeleted = false },
                new MaGiamGia { Ma = "KM004", MoTa = "Mã test nội bộ đã xóa", Loai = "PhanTram", GiaTri = 50, GiamToiDa = 100000, DonToiThieu = 0, NgayBatDau = now.AddDays(-10), NgayKetThuc = now.AddDays(10), SoLuotToiDa = 10, SoLuotDaDung = 0, HienThi = false, IsDeleted = true }
            };
            db.MaGiamGias.AddRange(vouchers);
            await db.SaveChangesAsync();

            var dh1 = new DonHang
            {
                TaiKhoanId = accounts[3].Id,
                MaGiamGiaId = vouchers[0].Id,
                MaDon = "DH001",
                NgayDat = now.AddDays(-15),
                TrangThai = "HoanThanh",
                PhuongThucThanhToan = "ChuyenKhoan",
                DaThanhToan = true,
                TenNguoiNhan = "Phạm Đức Huy",
                SoDienThoaiNhan = "0912345671",
                DiaChiGiaoHang = "Số 15 Ngõ 68 Cầu Giấy, Phường Dịch Vọng, Quận Cầu Giấy, Thành phố Hà Nội",
                TamTinh = 37490000,
                TienGiam = 1500000
            };
            var dh2 = new DonHang
            {
                TaiKhoanId = accounts[4].Id,
                MaGiamGiaId = vouchers[1].Id,
                MaDon = "DH002",
                NgayDat = now.AddDays(-10),
                TrangThai = "HoanThanh",
                PhuongThucThanhToan = "ViDienTu",
                DaThanhToan = true,
                TenNguoiNhan = "Vũ Thu Trang",
                SoDienThoaiNhan = "0912345672",
                DiaChiGiaoHang = "Số 42 Hai Bà Trưng, Phường Tràng Tiền, Quận Hoàn Kiếm, Thành phố Hà Nội",
                TamTinh = 28500000,
                TienGiam = 500000
            };
            db.DonHangs.AddRange(dh1, dh2);
            await db.SaveChangesAsync();

            db.ChiTietDonHangs.AddRange(new[]
            {
                new ChiTietDonHang { DonHangId = dh1.Id, SanPhamId = products[0].Id, DonGia = 32990000, SoLuong = 1 },
                new ChiTietDonHang { DonHangId = dh1.Id, SanPhamId = products[4].Id, DonGia = 4500000, SoLuong = 1 },
                new ChiTietDonHang { DonHangId = dh2.Id, SanPhamId = products[2].Id, DonGia = 28500000, SoLuong = 1 }
            });
            db.LichSuDonHangs.AddRange(new[]
            {
                new LichSuDonHang { DonHangId = dh1.Id, TaiKhoanId = accounts[3].Id, TrangThai = "ChoXacNhan", ThoiDiem = now.AddDays(-15), GhiChu = "Khách hàng đặt đơn" },
                new LichSuDonHang { DonHangId = dh1.Id, TaiKhoanId = accounts[1].Id, TrangThai = "HoanThanh", ThoiDiem = now.AddDays(-12), GhiChu = "Giao hàng thành công" }
            });
            await db.SaveChangesAsync();
        }
    }
}
