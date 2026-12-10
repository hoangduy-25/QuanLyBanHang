using System;
using System.Threading.Tasks;
using System.Web.Http;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.MaGiamGia;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [RoutePrefix("api/ma-giam-gia")]
    public class MaGiamGiaController : BaseApiController
    {
        private readonly IMaGiamGiaService _service;

        public MaGiamGiaController()
        {
            _service = new MaGiamGiaService(UnitOfWork);
        }

        public MaGiamGiaController(IMaGiamGiaService service) : base(null)
        {
            _service = service;
        }

        // UC-45: GET /api/ma-giam-gia (Công khai / Khách hàng chỉ xem mã khả dụng; Quản lý xem tất cả)
        [HttpGet, Route("")]
        [JwtAuthorize(Optional = true)]
        public async Task<IHttpActionResult> XemDanhSach()
        {
            var res = await _service.XemDanhSachAsync(IsManager);
            return OkApi(res);
        }

        // UC-46: GET /api/ma-giam-gia/tim-kiem (Công khai / Khách hàng / Quản lý)
        [HttpGet, Route("tim-kiem")]
        [JwtAuthorize(Optional = true)]
        public async Task<IHttpActionResult> TimKiem([FromUri] string tuKhoa = null)
        {
            var res = await _service.TimKiemAsync(tuKhoa, IsManager);
            return OkApi(res);
        }

        // UC-47: GET /api/ma-giam-gia/{id} (Công khai / Khách hàng / Quản lý)
        [HttpGet, Route("{id:int}")]
        [JwtAuthorize(Optional = true)]
        public async Task<IHttpActionResult> XemChiTiet(int id)
        {
            var res = await _service.XemChiTietAsync(id, IsManager);
            return OkApi(res);
        }

        // UC-48: POST /api/ma-giam-gia
        [HttpPost, Route("")]
        [JwtAuthorize(Permission = Permissions.VouchersCreate)]
        public async Task<IHttpActionResult> Them([FromBody] TaoMaGiamGiaRequest request)
        {
            var res = await _service.ThemAsync(request);
            return CreatedApi(res, "Thêm mã giảm giá thành công.");
        }

        // UC-49: PUT /api/ma-giam-gia/{id}
        [HttpPut, Route("{id:int}")]
        [JwtAuthorize(Permission = Permissions.VouchersEdit)]
        public async Task<IHttpActionResult> Sua(int id, [FromBody] SuaMaGiamGiaRequest request)
        {
            var res = await _service.SuaAsync(id, request);
            return OkApi(res, "Cập nhật mã giảm giá thành công.");
        }

        // UC-50: DELETE /api/ma-giam-gia/{id}
        [HttpDelete, Route("{id:int}")]
        [JwtAuthorize(Permission = Permissions.VouchersDelete)]
        public async Task<IHttpActionResult> Xoa(int id)
        {
            var msg = await _service.XoaAsync(id);
            return OkApi<object>(null, msg);
        }
    }
}
