using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.SanPham;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/san-pham")]
    public class SanPhamController : BaseApiController
    {
        private readonly ISanPhamService _service;

        public SanPhamController(ISanPhamService service)
        {
            _service = service;
        }

        // UC-17: GET /api/san-pham
        [HttpGet("")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> XemDanhSach([FromQuery] SanPhamFilterQuery query)
        {
            var res = await _service.XemDanhSachAsync(query, IsManager);
            return OkApi(res);
        }

        // UC-19: GET /api/san-pham/tim-kiem
        [HttpGet("tim-kiem")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> TimKiem([FromQuery] SanPhamFilterQuery query)
        {
            var res = await _service.TimKiemAsync(query, IsManager);
            return OkApi(res);
        }

        // UC-18: GET /api/san-pham/{id}
        [HttpGet("{id:int}")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> XemChiTiet(int id)
        {
            var res = await _service.XemChiTietAsync(id, IsManager);
            return OkApi(res);
        }

        // UC-20: POST /api/san-pham
        [HttpPost("")]
        [JwtAuthorize(Permission = Permissions.ProductsCreate)]
        public async Task<IActionResult> Them([FromBody] TaoSanPhamRequest request)
        {
            var res = await _service.ThemAsync(request, CurrentUserId.Value);
            return CreatedApi(res, "Thêm sản phẩm thành công.");
        }

        // UC-21: PUT /api/san-pham/{id}
        [HttpPut("{id:int}")]
        [JwtAuthorize(Permission = Permissions.ProductsEdit)]
        public async Task<IActionResult> Sua(int id, [FromBody] SuaSanPhamRequest request)
        {
            var res = await _service.SuaAsync(id, request);
            return OkApi(res, "Cập nhật sản phẩm thành công.");
        }

        // UC-22: DELETE /api/san-pham/{id}
        [HttpDelete("{id:int}")]
        [JwtAuthorize(Permission = Permissions.ProductsDelete)]
        public async Task<IActionResult> Xoa(int id)
        {
            await _service.XoaAsync(id);
            return OkApi<object>(null, "Xóa sản phẩm thành công.");
        }

        // UC-23: PATCH /api/san-pham/{id}/an-hien
        [HttpPatch("{id:int}/an-hien")]
        [JwtAuthorize(Permission = Permissions.ProductsVisibility)]
        public async Task<IActionResult> AnHien(int id, [FromBody] AnHienSanPhamRequest request)
        {
            var res = await _service.AnHienAsync(id, request);
            return OkApi(res, "Cập nhật trạng thái hiển thị sản phẩm thành công.");
        }
    }
}
