using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.DiaChi;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/dia-chi")]
    [JwtAuthorize(Permission = Permissions.AddressesManage)]
    public class DiaChiController : BaseApiController
    {
        private readonly IDiaChiService _service;

        public DiaChiController(IDiaChiService service)
        {
            _service = service;
        }

        // UC-07: GET /api/dia-chi
        [HttpGet("")]
        public async Task<IActionResult> XemSoDiaChi()
        {
            var res = await _service.XemSoDiaChiAsync(CurrentUserId.Value);
            return OkApi(res);
        }

        // UC-07: POST /api/dia-chi
        [HttpPost("")]
        public async Task<IActionResult> ThemDiaChi([FromBody] TaoSuaDiaChiRequest request)
        {
            var res = await _service.ThemDiaChiAsync(CurrentUserId.Value, request);
            return CreatedApi(res, "Thêm địa chỉ nhận hàng thành công.");
        }

        // UC-07: PUT /api/dia-chi/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> SuaDiaChi(int id, [FromBody] TaoSuaDiaChiRequest request)
        {
            var res = await _service.SuaDiaChiAsync(CurrentUserId.Value, id, request);
            return OkApi(res, "Cập nhật địa chỉ nhận hàng thành công.");
        }

        // UC-07: DELETE /api/dia-chi/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> XoaDiaChi(int id)
        {
            await _service.XoaDiaChiAsync(CurrentUserId.Value, id);
            return OkApi<object>(null, "Xóa địa chỉ nhận hàng thành công.");
        }

        // UC-07: PATCH /api/dia-chi/{id}/mac-dinh
        [HttpPatch("{id:int}/mac-dinh")]
        public async Task<IActionResult> DatMacDinh(int id)
        {
            var res = await _service.DatMacDinhAsync(CurrentUserId.Value, id);
            return OkApi(res, "Đã đặt làm địa chỉ mặc định.");
        }
    }
}
