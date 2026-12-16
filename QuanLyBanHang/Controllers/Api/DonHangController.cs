using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.DonHang;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/don-hang")]
    public class DonHangController : BaseApiController
    {
        private readonly IDonHangService _service;

        public DonHangController(IDonHangService service)
        {
            _service = service;
        }

        // UC-38: GET /api/don-hang
        [HttpGet("")]
        [JwtAuthorize(Permission = Permissions.OrdersView)]
        public async Task<IActionResult> XemDanhSach([FromQuery] DonHangFilterQuery query)
        {
            var res = await _service.XemDanhSachAsync(CurrentUserId.Value, CurrentUserRole, query);
            return OkApi(res);
        }

        // UC-39: GET /api/don-hang/{id}
        [HttpGet("{id:int}")]
        [JwtAuthorize(Permission = Permissions.OrdersView)]
        public async Task<IActionResult> XemChiTiet(int id)
        {
            var res = await _service.XemChiTietAsync(CurrentUserId.Value, CurrentUserRole, id);
            return OkApi(res);
        }

        // UC-41: PATCH /api/don-hang/{id}/huy
        [HttpPatch("{id:int}/huy")]
        [JwtAuthorize(Permission = Permissions.OrdersCancel)]
        public async Task<IActionResult> Huy(int id, [FromBody] HuyDonHangRequest request)
        {
            await _service.HuyAsync(CurrentUserId.Value, CurrentUserRole, id, request);
            return OkApi<object>(null, "Hủy đơn hàng thành công.");
        }

        // UC-42: GET /api/don-hang/{id}/hanh-trinh
        [HttpGet("{id:int}/hanh-trinh")]
        [JwtAuthorize(Permission = Permissions.OrdersTrack)]
        public async Task<IActionResult> TraCuuHanhTrinh(int id)
        {
            var res = await _service.TraCuuHanhTrinhAsync(CurrentUserId.Value, id);
            return OkApi(res);
        }

        // UC-42: GET /api/don-hang/tra-cuu/{maDon}/hanh-trinh
        [HttpGet("tra-cuu/{maDon}/hanh-trinh")]
        [JwtAuthorize(Permission = Permissions.OrdersTrack)]
        public async Task<IActionResult> TraCuuHanhTrinhTheoMaDon(string maDon)
        {
            var res = await _service.TraCuuHanhTrinhTheoMaDonAsync(CurrentUserId.Value, maDon);
            return OkApi(res);
        }

        // UC-43: PATCH /api/don-hang/{id}/xac-nhan
        [HttpPatch("{id:int}/xac-nhan")]
        [JwtAuthorize(Permission = Permissions.OrdersConfirm)]
        public async Task<IActionResult> XacNhan(int id)
        {
            await _service.XacNhanAsync(CurrentUserId.Value, id);
            return OkApi<object>(null, "Xác nhận đơn hàng thành công.");
        }

        // UC-44: PATCH /api/don-hang/{id}/trang-thai
        [HttpPatch("{id:int}/trang-thai")]
        [JwtAuthorize(Permission = Permissions.OrdersUpdateStatus)]
        public async Task<IActionResult> CapNhatTrangThai(int id, [FromBody] CapNhatTrangThaiDonHangRequest request)
        {
            await _service.CapNhatTrangThaiAsync(CurrentUserId.Value, id, request);
            return OkApi<object>(null, "Cập nhật trạng thái đơn hàng thành công.");
        }
    }
}
