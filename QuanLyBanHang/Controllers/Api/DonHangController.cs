using System;
using System.Threading.Tasks;
using System.Web.Http;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.DonHang;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [RoutePrefix("api/don-hang")]
    public class DonHangController : BaseApiController
    {
        private readonly IDonHangService _service;

        public DonHangController()
        {
            _service = new DonHangService(UnitOfWork);
        }

        public DonHangController(IDonHangService service) : base(null)
        {
            _service = service;
        }

        // UC-38: GET /api/don-hang
        [HttpGet, Route("")]
        [JwtAuthorize(Permission = Permissions.OrdersView)]
        public async Task<IHttpActionResult> XemDanhSach([FromUri] DonHangFilterQuery query)
        {
            var res = await _service.XemDanhSachAsync(CurrentUserId.Value, CurrentUserRole, query);
            return OkApi(res);
        }

        // UC-39: GET /api/don-hang/{id}
        [HttpGet, Route("{id:int}")]
        [JwtAuthorize(Permission = Permissions.OrdersView)]
        public async Task<IHttpActionResult> XemChiTiet(int id)
        {
            var res = await _service.XemChiTietAsync(CurrentUserId.Value, CurrentUserRole, id);
            return OkApi(res);
        }

        // UC-41: PATCH /api/don-hang/{id}/huy
        [HttpPatch, Route("{id:int}/huy")]
        [JwtAuthorize(Permission = Permissions.OrdersCancel)]
        public async Task<IHttpActionResult> Huy(int id, [FromBody] HuyDonHangRequest request)
        {
            await _service.HuyAsync(CurrentUserId.Value, CurrentUserRole, id, request);
            return OkApi<object>(null, "Hủy đơn hàng thành công.");
        }

        // UC-42: GET /api/don-hang/{id}/hanh-trinh
        [HttpGet, Route("{id:int}/hanh-trinh")]
        [JwtAuthorize(Permission = Permissions.OrdersTrack)]
        public async Task<IHttpActionResult> TraCuuHanhTrinh(int id)
        {
            var res = await _service.TraCuuHanhTrinhAsync(CurrentUserId.Value, id);
            return OkApi(res);
        }

        // UC-42: GET /api/don-hang/tra-cuu/{maDon}/hanh-trinh
        [HttpGet, Route("tra-cuu/{maDon}/hanh-trinh")]
        [JwtAuthorize(Permission = Permissions.OrdersTrack)]
        public async Task<IHttpActionResult> TraCuuHanhTrinhTheoMaDon(string maDon)
        {
            var res = await _service.TraCuuHanhTrinhTheoMaDonAsync(CurrentUserId.Value, maDon);
            return OkApi(res);
        }

        // UC-43: PATCH /api/don-hang/{id}/xac-nhan
        [HttpPatch, Route("{id:int}/xac-nhan")]
        [JwtAuthorize(Permission = Permissions.OrdersConfirm)]
        public async Task<IHttpActionResult> XacNhan(int id)
        {
            await _service.XacNhanAsync(CurrentUserId.Value, id);
            return OkApi<object>(null, "Xác nhận đơn hàng thành công.");
        }

        // UC-44: PATCH /api/don-hang/{id}/trang-thai
        [HttpPatch, Route("{id:int}/trang-thai")]
        [JwtAuthorize(Permission = Permissions.OrdersUpdateStatus)]
        public async Task<IHttpActionResult> CapNhatTrangThai(int id, [FromBody] CapNhatTrangThaiDonHangRequest request)
        {
            await _service.CapNhatTrangThaiAsync(CurrentUserId.Value, id, request);
            return OkApi<object>(null, "Cập nhật trạng thái đơn hàng thành công.");
        }
    }
}
