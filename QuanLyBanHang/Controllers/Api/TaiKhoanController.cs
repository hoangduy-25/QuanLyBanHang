using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.TaiKhoan;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/tai-khoan")]
    public class TaiKhoanController : BaseApiController
    {
        private readonly ITaiKhoanService _service;

        public TaiKhoanController(ITaiKhoanService service)
        {
            _service = service;
        }

        // UC-06: GET /api/tai-khoan/ho-so
        [HttpGet("ho-so")]
        [JwtAuthorize(Permission = Permissions.ProfileView)]
        public async Task<IActionResult> LayHoSo()
        {
            var res = await _service.LayHoSoAsync(CurrentUserId.Value);
            return OkApi(res);
        }

        // UC-06: PUT /api/tai-khoan/ho-so
        [HttpPut("ho-so")]
        [JwtAuthorize(Permission = Permissions.ProfileEdit)]
        public async Task<IActionResult> CapNhatThongTinCaNhan([FromBody] CapNhatHoSoRequest request)
        {
            var res = await _service.CapNhatThongTinCaNhanAsync(CurrentUserId.Value, request);
            return OkApi(res, "Cập nhật thông tin cá nhân thành công.");
        }

        // UC-08: GET /api/tai-khoan
        [HttpGet("")]
        [JwtAuthorize(Permission = Permissions.AccountsView)]
        public async Task<IActionResult> XemDanhSach([FromQuery] TaiKhoanFilterQuery query)
        {
            var res = await _service.XemDanhSachAsync(query);
            return OkApi(res);
        }

        // UC-09: GET /api/tai-khoan/tim-kiem
        [HttpGet("tim-kiem")]
        [JwtAuthorize(Permission = Permissions.AccountsView)]
        public async Task<IActionResult> TimKiem([FromQuery] TaiKhoanFilterQuery query)
        {
            var res = await _service.TimKiemAsync(query);
            return OkApi(res);
        }

        // UC-10: PATCH /api/tai-khoan/{id}/khoa
        [HttpPatch("{id:int}/khoa")]
        [JwtAuthorize(Permission = Permissions.AccountsLock)]
        public async Task<IActionResult> Khoa(int id, [FromBody] KhoaTaiKhoanRequest request)
        {
            var res = await _service.KhoaAsync(CurrentUserId.Value, id, request);
            return OkApi(res, "Khóa tài khoản khách hàng thành công.");
        }

        // UC-10: PATCH /api/tai-khoan/{id}/mo-khoa
        [HttpPatch("{id:int}/mo-khoa")]
        [JwtAuthorize(Permission = Permissions.AccountsLock)]
        public async Task<IActionResult> MoKhoa(int id)
        {
            var res = await _service.MoKhoaAsync(CurrentUserId.Value, id);
            return OkApi(res, "Mở khóa tài khoản khách hàng thành công.");
        }

        // UC-10: GET /api/tai-khoan/{id}/lich-su-khoa
        [HttpGet("{id:int}/lich-su-khoa")]
        [JwtAuthorize(Permission = Permissions.AccountsLock)]
        public async Task<IActionResult> XemLichSuKhoa(int id)
        {
            var res = await _service.XemLichSuKhoaAsync(id);
            return OkApi(res);
        }
    }
}
