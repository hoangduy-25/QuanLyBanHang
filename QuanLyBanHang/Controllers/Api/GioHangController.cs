using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.GioHang;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/gio-hang")]
    public class GioHangController : BaseApiController
    {
        private readonly IGioHangService _service;

        public GioHangController(IGioHangService service)
        {
            _service = service;
        }

        // UC-29: GET /api/gio-hang
        [HttpGet("")]
        [JwtAuthorize(Permission = Permissions.CartManage)]
        public async Task<IActionResult> XemGioHang()
        {
            var res = await _service.XemGioHangAsync(CurrentUserId.Value);
            return OkApi(res);
        }

        // UC-30: POST /api/gio-hang/san-pham
        [HttpPost("san-pham")]
        [JwtAuthorize(Permission = Permissions.CartManage)]
        public async Task<IActionResult> ThemSanPham([FromBody] ThemVaoGioRequest request)
        {
            var res = await _service.ThemSanPhamAsync(CurrentUserId.Value, request);
            return OkApi(res, "Đã thêm sản phẩm vào giỏ hàng.");
        }

        // UC-31: PUT /api/gio-hang/san-pham/{sanPhamId}
        [HttpPut("san-pham/{sanPhamId:int}")]
        [JwtAuthorize(Permission = Permissions.CartManage)]
        public async Task<IActionResult> SuaSoLuong(int sanPhamId, [FromBody] SuaSoLuongGioRequest request)
        {
            var res = await _service.SuaSoLuongAsync(CurrentUserId.Value, sanPhamId, request);
            return OkApi(res, "Cập nhật số lượng giỏ hàng thành công.");
        }

        // UC-32: DELETE /api/gio-hang/san-pham/{sanPhamId}
        [HttpDelete("san-pham/{sanPhamId:int}")]
        [JwtAuthorize(Permission = Permissions.CartManage)]
        public async Task<IActionResult> XoaSanPham(int sanPhamId)
        {
            var res = await _service.XoaSanPhamAsync(CurrentUserId.Value, sanPhamId);
            return OkApi(res, "Đã xóa sản phẩm khỏi giỏ hàng.");
        }

        // UC-33: GET /api/gio-hang/yeu-thich
        [HttpGet("yeu-thich")]
        [JwtAuthorize(Permission = Permissions.WishlistManage)]
        public async Task<IActionResult> XemYeuThich()
        {
            var res = await _service.XemYeuThichAsync(CurrentUserId.Value);
            return OkApi(res);
        }

        // UC-33: POST /api/gio-hang/yeu-thich/{sanPhamId}
        [HttpPost("yeu-thich/{sanPhamId:int}")]
        [JwtAuthorize(Permission = Permissions.WishlistManage)]
        public async Task<IActionResult> ThemYeuThich(int sanPhamId)
        {
            await _service.ThemYeuThichAsync(CurrentUserId.Value, sanPhamId);
            return OkApi<object>(null, "Đã thêm sản phẩm vào danh sách yêu thích.");
        }

        // UC-33: DELETE /api/gio-hang/yeu-thich/{sanPhamId}
        [HttpDelete("yeu-thich/{sanPhamId:int}")]
        [JwtAuthorize(Permission = Permissions.WishlistManage)]
        public async Task<IActionResult> XoaYeuThich(int sanPhamId)
        {
            await _service.XoaYeuThichAsync(CurrentUserId.Value, sanPhamId);
            return OkApi<object>(null, "Đã bỏ sản phẩm khỏi danh sách yêu thích.");
        }
    }
}
