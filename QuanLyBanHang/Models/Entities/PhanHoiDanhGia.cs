using System;

namespace QuanLyBanHang.Models.Entities
{
    /// <summary>
    /// Bảng dbo.PhanHoiDanhGia (6 cột) - UC-51, UC-57.
    /// Quan hệ 1..0..1 với DanhGia được đảm bảo bởi UNIQUE(DanhGiaId) trong SQL.
    /// </summary>
    public class PhanHoiDanhGia
    {
        public PhanHoiDanhGia()
        {
            IsDeleted = false;
            NgayTao = DateTimeOffset.Now;
        }

        public int Id { get; set; }
        public int DanhGiaId { get; set; }
        public int TaiKhoanId { get; set; }
        public string NoiDung { get; set; }
        public bool IsDeleted { get; set; }
        public DateTimeOffset NgayTao { get; set; }
        public DateTimeOffset? NgayCapNhat { get; set; }

        public virtual DanhGia DanhGia { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; }
    }
}
