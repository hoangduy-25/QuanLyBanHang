using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.DatHang;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/dat-hang")]
    [JwtAuthorize(Permission = Permissions.CheckoutExecute)]
    public class DatHangController : BaseApiController
    {
        private readonly IDatHangService _service;

        public DatHangController(IDatHangService service)
        {
            _service = service;
        }

        // UC-34: POST /api/dat-hang/chon-dia-chi
        [HttpPost("chon-dia-chi")]
        public async Task<IActionResult> ChonDiaChi([FromBody] ChonDiaChiRequest request)
        {
            var res = await _service.ChonDiaChiAsync(CurrentUserId.Value, request);
            return OkApi(res);
        }

        // UC-35: POST /api/dat-hang/ap-dung-ma-giam-gia
        [HttpPost("ap-dung-ma-giam-gia")]
        public async Task<IActionResult> ApDungMaGiamGia([FromBody] ApDungMaGiamGiaRequest request)
        {
            var res = await _service.ApDungMaGiamGiaAsync(CurrentUserId.Value, request);
            return OkApi(res, "Áp dụng mã giảm giá thành công.");
        }

        // UC-36: POST /api/dat-hang/chon-phuong-thuc-thanh-toan
        [HttpPost("chon-phuong-thuc-thanh-toan")]
        public async Task<IActionResult> ChonPhuongThucThanhToan([FromBody] ChonPhuongThucThanhToanRequest request)
        {
            var res = await _service.ChonPhuongThucThanhToanAsync(CurrentUserId.Value, request);
            return OkApi(res);
        }

        // UC-40: POST /api/dat-hang/xem-truoc
        [HttpPost("xem-truoc")]
        public async Task<IActionResult> XemTruoc([FromBody] XemTruocDatHangRequest request)
        {
            var res = await _service.XemTruocAsync(CurrentUserId.Value, request);
            return OkApi(res);
        }

        // UC-37 & UC-40: POST /api/dat-hang/xac-nhan
        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanDatHang([FromBody] XacNhanDatHangRequest request)
        {
            var res = await _service.XacNhanDatHangAsync(CurrentUserId.Value, request);
            return CreatedApi(res, "Đặt hàng thành công.");
        }
    }
}
