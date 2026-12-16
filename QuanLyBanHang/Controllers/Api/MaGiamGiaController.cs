using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.MaGiamGia;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/ma-giam-gia")]
    public class MaGiamGiaController : BaseApiController
    {
        private readonly IMaGiamGiaService _service;

        public MaGiamGiaController(IMaGiamGiaService service)
        {
            _service = service;
        }

        // UC-45: GET /api/ma-giam-gia (Công khai / Khách hàng chỉ xem mã khả dụng; Quản lý xem tất cả)
        [HttpGet("")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> XemDanhSach()
        {
            var res = await _service.XemDanhSachAsync(IsManager);
            return OkApi(res);
        }

        // UC-46: GET /api/ma-giam-gia/tim-kiem (Công khai / Khách hàng / Quản lý)
        [HttpGet("tim-kiem")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> TimKiem([FromQuery] string tuKhoa = null)
        {
            var res = await _service.TimKiemAsync(tuKhoa, IsManager);
            return OkApi(res);
        }

        // UC-47: GET /api/ma-giam-gia/{id} (Công khai / Khách hàng / Quản lý)
        [HttpGet("{id:int}")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> XemChiTiet(int id)
        {
            var res = await _service.XemChiTietAsync(id, IsManager);
            return OkApi(res);
        }

        // UC-48: POST /api/ma-giam-gia
        [HttpPost("")]
        [JwtAuthorize(Permission = Permissions.VouchersCreate)]
        public async Task<IActionResult> Them([FromBody] TaoMaGiamGiaRequest request)
        {
            var res = await _service.ThemAsync(request);
            return CreatedApi(res, "Thêm mã giảm giá thành công.");
        }

        // UC-49: PUT /api/ma-giam-gia/{id}
        [HttpPut("{id:int}")]
        [JwtAuthorize(Permission = Permissions.VouchersEdit)]
        public async Task<IActionResult> Sua(int id, [FromBody] SuaMaGiamGiaRequest request)
        {
            var res = await _service.SuaAsync(id, request);
            return OkApi(res, "Cập nhật mã giảm giá thành công.");
        }

        // UC-50: DELETE /api/ma-giam-gia/{id}
        [HttpDelete("{id:int}")]
        [JwtAuthorize(Permission = Permissions.VouchersDelete)]
        public async Task<IActionResult> Xoa(int id)
        {
            var msg = await _service.XoaAsync(id);
            return OkApi<object>(null, msg);
        }
    }
}
