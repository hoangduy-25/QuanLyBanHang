using System;
using System.Threading.Tasks;
using System.Web.Http;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.TaiKhoan;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [RoutePrefix("api/tai-khoan")]
    public class TaiKhoanController : BaseApiController
    {
        private readonly ITaiKhoanService _service;

        public TaiKhoanController()
        {
            _service = new TaiKhoanService(UnitOfWork);
        }

        // UC-06: GET /api/tai-khoan/ho-so
        [HttpGet, Route("ho-so")]
        [JwtAuthorize(Permission = Permissions.ProfileView)]
        public async Task<IHttpActionResult> LayHoSo()
        {
            var res = await _service.LayHoSoAsync(CurrentUserId.Value);
            return OkApi(res);
        }

        // UC-06: PUT /api/tai-khoan/ho-so
        [HttpPut, Route("ho-so")]
        [JwtAuthorize(Permission = Permissions.ProfileEdit)]
        public async Task<IHttpActionResult> CapNhatThongTinCaNhan([FromBody] CapNhatHoSoRequest request)
        {
            var res = await _service.CapNhatThongTinCaNhanAsync(CurrentUserId.Value, request);
            return OkApi(res, "Cập nhật thông tin cá nhân thành công.");
        }

        // UC-08: GET /api/tai-khoan
        [HttpGet, Route("")]
        [JwtAuthorize(Permission = Permissions.AccountsView)]
        public async Task<IHttpActionResult> XemDanhSach([FromUri] TaiKhoanFilterQuery query)
        {
            var res = await _service.XemDanhSachAsync(query);
            return OkApi(res);
        }

        // UC-09: GET /api/tai-khoan/tim-kiem
        [HttpGet, Route("tim-kiem")]
        [JwtAuthorize(Permission = Permissions.AccountsView)]
        public async Task<IHttpActionResult> TimKiem([FromUri] TaiKhoanFilterQuery query)
        {
            var res = await _service.TimKiemAsync(query);
            return OkApi(res);
        }

        // UC-10: PATCH /api/tai-khoan/{id}/khoa
        [HttpPatch, Route("{id:int}/khoa")]
        [JwtAuthorize(Permission = Permissions.AccountsLock)]
        public async Task<IHttpActionResult> Khoa(int id, [FromBody] KhoaTaiKhoanRequest request)
        {
            var res = await _service.KhoaAsync(CurrentUserId.Value, id, request);
            return OkApi(res, "Khóa tài khoản khách hàng thành công.");
        }

        // UC-10: PATCH /api/tai-khoan/{id}/mo-khoa
        [HttpPatch, Route("{id:int}/mo-khoa")]
        [JwtAuthorize(Permission = Permissions.AccountsLock)]
        public async Task<IHttpActionResult> MoKhoa(int id)
        {
            var res = await _service.MoKhoaAsync(CurrentUserId.Value, id);
            return OkApi(res, "Mở khóa tài khoản khách hàng thành công.");
        }

        // UC-10: GET /api/tai-khoan/{id}/lich-su-khoa
        [HttpGet, Route("{id:int}/lich-su-khoa")]
        [JwtAuthorize(Permission = Permissions.AccountsLock)]
        public async Task<IHttpActionResult> XemLichSuKhoa(int id)
        {
            var res = await _service.XemLichSuKhoaAsync(id);
            return OkApi(res);
        }
    }
}
