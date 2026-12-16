using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.DanhMuc;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/danh-muc")]
    public class DanhMucController : BaseApiController
    {
        private readonly IDanhMucService _service;

        public DanhMucController(IDanhMucService service)
        {
            _service = service;
        }

        // UC-11: GET /api/danh-muc
        [HttpGet("")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> XemDanhSach()
        {
            var res = await _service.XemDanhSachAsync(IsManager);
            return OkApi(res);
        }

        // UC-12: GET /api/danh-muc/tim-kiem?tuKhoa=...
        [HttpGet("tim-kiem")]
        [JwtAuthorize(Optional = true)]
        public async Task<IActionResult> TimKiem([FromQuery] string tuKhoa = null)
        {
            var res = await _service.TimKiemAsync(tuKhoa, IsManager);
            return OkApi(res);
        }

        // UC-13: POST /api/danh-muc
        [HttpPost("")]
        [JwtAuthorize(Permission = Permissions.CategoriesManage)]
        public async Task<IActionResult> Them([FromBody] TaoSuaDanhMucRequest request)
        {
            var res = await _service.ThemAsync(request);
            return CreatedApi(res, "Thêm danh mục thành công.");
        }

        // UC-14: PUT /api/danh-muc/{id}
        [HttpPut("{id:int}")]
        [JwtAuthorize(Permission = Permissions.CategoriesManage)]
        public async Task<IActionResult> Sua(int id, [FromBody] TaoSuaDanhMucRequest request)
        {
            var res = await _service.SuaAsync(id, request);
            return OkApi(res, "Cập nhật danh mục thành công.");
        }

        // UC-15: DELETE /api/danh-muc/{id}
        [HttpDelete("{id:int}")]
        [JwtAuthorize(Permission = Permissions.CategoriesManage)]
        public async Task<IActionResult> Xoa(int id)
        {
            await _service.XoaAsync(id);
            return OkApi<object>(null, "Xóa danh mục thành công.");
        }

        // UC-16: PATCH /api/danh-muc/{id}/an-hien
        [HttpPatch("{id:int}/an-hien")]
        [JwtAuthorize(Permission = Permissions.CategoriesManage)]
        public async Task<IActionResult> AnHien(int id, [FromBody] AnHienDanhMucRequest request)
        {
            var res = await _service.AnHienAsync(id, request);
            return OkApi(res, "Cập nhật trạng thái hiển thị danh mục thành công.");
        }
    }
}
