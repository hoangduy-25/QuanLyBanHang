using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.Kho;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/kho")]
    public class KhoController : BaseApiController
    {
        private readonly IKhoService _service;

        public KhoController(IKhoService service)
        {
            _service = service;
        }

        // UC-24: GET /api/kho
        [HttpGet("")]
        [JwtAuthorize(Permission = Permissions.InventoryView)]
        public async Task<IActionResult> XemTonKho([FromQuery] TonKhoFilterQuery query)
        {
            var res = await _service.XemTonKhoAsync(query);
            return OkApi(res);
        }

        // UC-25: POST /api/kho/nhap-tang
        [HttpPost("nhap-tang")]
        [JwtAuthorize(Permission = Permissions.InventoryImport)]
        public async Task<IActionResult> NhapTang([FromBody] NhapTangKhoRequest request)
        {
            var res = await _service.NhapTangAsync(CurrentUserId.Value, request);
            return OkApi(res, "Nhập hàng tăng tồn kho thành công.");
        }

        // UC-26: POST /api/kho/dieu-chinh-giam
        [HttpPost("dieu-chinh-giam")]
        [JwtAuthorize(Permission = Permissions.InventoryAdjust)]
        public async Task<IActionResult> DieuChinhGiam([FromBody] DieuChinhGiamKhoRequest request)
        {
            var res = await _service.DieuChinhGiamAsync(CurrentUserId.Value, request);
            var msg = "Điều chỉnh giảm tồn kho thành công.";
            if (res.SoLuongTon == 0)
                msg += " Cảnh báo: Sản phẩm đã hết hàng (tồn = 0).";
            else if (res.SoLuongTon <= res.NguongToiThieu)
                msg += string.Format(" Cảnh báo: Tồn kho ({0}) đã chạm hoặc thấp hơn ngưỡng tối thiểu ({1}).", res.SoLuongTon, res.NguongToiThieu);
            return OkApi(res, msg);
        }

        // UC-27: PATCH /api/kho/{id}/nguong-toi-thieu
        [HttpPatch("{id:int}/nguong-toi-thieu")]
        [JwtAuthorize(Permission = Permissions.InventoryThreshold)]
        public async Task<IActionResult> DatNguongToiThieu(int id, [FromBody] DatNguongToiThieuRequest request)
        {
            var res = await _service.DatNguongToiThieuAsync(id, request);
            return OkApi(res, "Cập nhật ngưỡng tồn kho tối thiểu thành công.");
        }

        // UC-28: GET /api/kho/lich-su
        [HttpGet("lich-su")]
        [JwtAuthorize(Permission = Permissions.InventoryHistory)]
        public async Task<IActionResult> XemLichSu([FromQuery] BienDongKhoFilterQuery query)
        {
            var res = await _service.XemLichSuAsync(query);
            return OkApi(res);
        }
    }
}
