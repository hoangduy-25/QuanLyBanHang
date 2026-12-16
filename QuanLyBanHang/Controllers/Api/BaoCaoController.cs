using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.BaoCao;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/bao-cao")]
    public class BaoCaoController : BaseApiController
    {
        private readonly IBaoCaoService _service;

        public BaoCaoController(IBaoCaoService service)
        {
            _service = service;
        }

        // UC-58: GET /api/bao-cao/tong-quan
        [HttpGet("tong-quan")]
        [JwtAuthorize(Permission = Permissions.ReportsView)]
        public async Task<IActionResult> XemTongQuan([FromQuery] DateTimeOffset? tuNgay = null, [FromQuery] DateTimeOffset? denNgay = null)
        {
            var res = await _service.XemTongQuanAsync(tuNgay, denNgay);
            return OkApi(res);
        }

        // UC-59: GET /api/bao-cao/doanh-thu
        [HttpGet("doanh-thu")]
        [JwtAuthorize(Permission = Permissions.ReportsView)]
        public async Task<IActionResult> XemBieuDoDoanhThu(
            [FromQuery] DateTimeOffset? tuNgay = null,
            [FromQuery] DateTimeOffset? denNgay = null,
            [FromQuery] string donVi = "ngay")
        {
            var res = await _service.XemBieuDoDoanhThuAsync(tuNgay, denNgay, donVi);
            return OkApi(res);
        }

        // UC-60: GET /api/bao-cao/san-pham-ban-chay
        [HttpGet("san-pham-ban-chay")]
        [JwtAuthorize(Permission = Permissions.ReportsView)]
        public async Task<IActionResult> XemSanPhamBanChay([FromQuery] SanPhamBanChayQuery query)
        {
            var res = await _service.XemSanPhamBanChayAsync(query);
            return OkApi(res);
        }

        // UC-61: GET /api/bao-cao/san-pham-ton-lau
        [HttpGet("san-pham-ton-lau")]
        [JwtAuthorize(Permission = Permissions.ReportsView)]
        public async Task<IActionResult> XemSanPhamTonLau([FromQuery] SanPhamTonLauQuery query)
        {
            var res = await _service.XemSanPhamTonLauAsync(query);
            return OkApi(res);
        }

        // UC-62: GET /api/bao-cao/in-bao-cao
        [HttpGet("in-bao-cao")]
        [JwtAuthorize(Permission = Permissions.ReportsPrint)]
        public async Task<IActionResult> InBaoCao(
            [FromQuery] string loaiBaoCao = "tong-quan",
            [FromQuery] DateTimeOffset? tuNgay = null,
            [FromQuery] DateTimeOffset? denNgay = null,
            [FromQuery] string donVi = "ngay",
            [FromQuery] int top = 10,
            [FromQuery] int soNgayTonLau = 30)
        {
            var html = await _service.InBaoCaoAsync(loaiBaoCao, tuNgay, denNgay, donVi, top, soNgayTonLau, CurrentUserName);
            return Content(html, "text/html", Encoding.UTF8);
        }
    }
}
