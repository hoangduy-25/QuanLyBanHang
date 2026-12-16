using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Models.DTOs.XacThuc;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Services.Interfaces;

namespace QuanLyBanHang.Controllers.Api
{
    [Route("api/xac-thuc")]
    public class XacThucController : BaseApiController
    {
        private readonly IXacThucService _service;
        private readonly RbacAuthorizationService _rbacService;

        public XacThucController(IXacThucService service, RbacAuthorizationService rbacService = null)
        {
            _service = service;
            _rbacService = rbacService ?? new RbacAuthorizationService();
        }

        // UC-01: POST /api/xac-thuc/dang-ky (Công khai)
        [HttpPost("dang-ky")]
        public async Task<IActionResult> DangKy([FromBody] DangKyRequest request)
        {
            var id = await _service.DangKyAsync(request);
            await _rbacService.TryAssignDefaultRoleAsync(id, "KhachHang");
            return CreatedApi(new { taiKhoanId = id }, "Đăng ký tài khoản thành công.");
        }

        // UC-02: POST /api/xac-thuc/dang-nhap (Công khai)
        [HttpPost("dang-nhap")]
        public async Task<IActionResult> DangNhap([FromBody] DangNhapRequest request)
        {
            var res = await _service.DangNhapAsync(request);
            var access = _rbacService.GetUserAccess(res.TaiKhoanId, res.VaiTro);
            res.Roles = access.Roles;
            res.Permissions = access.Permissions;
            res.AccessToken = JwtTokenHelper.GenerateToken(
                res.TaiKhoanId, res.HoTen, res.Email, res.VaiTro, res.ExpiresAt,
                res.PasswordStamp, res.TokenVersion, res.Roles, res.Permissions);
            return OkApi(res, "Đăng nhập thành công.");
        }

        // POST /api/xac-thuc/dang-xuat (Mọi vai trò đã đăng nhập có auth.logout)
        [HttpPost("dang-xuat")]
        [JwtAuthorize(Permission = Permissions.AuthLogout)]
        public async Task<IActionResult> DangXuat()
        {
            await _service.DangXuatAsync(CurrentUserId.Value);
            return OkApi<object>(null, "Đăng xuất thành công.");
        }

        // UC-01 & UC-05: GET /api/xac-thuc/danh-sach-cau-hoi (Công khai)
        [HttpGet("danh-sach-cau-hoi")]
        public IActionResult DanhSachCauHoi()
        {
            var list = _service.LayDanhSachCauHoiBaoMat();
            return OkApi(list);
        }

        // UC-03: GET /api/xac-thuc/cau-hoi-bao-mat?taiKhoan=... (Công khai)
        [HttpGet("cau-hoi-bao-mat")]
        public async Task<IActionResult> LayCauHoiBaoMat([FromQuery] string taiKhoan)
        {
            var res = await _service.LayCauHoiBaoMatAsync(taiKhoan);
            return OkApi(res);
        }

        // UC-03: POST /api/xac-thuc/quen-mat-khau (Công khai)
        [HttpPost("quen-mat-khau")]
        public async Task<IActionResult> QuenMatKhau([FromBody] QuenMatKhauRequest request)
        {
            await _service.QuenMatKhauAsync(request);
            return OkApi<object>(null, "Đặt lại mật khẩu thành công.");
        }

        // UC-04: POST /api/xac-thuc/doi-mat-khau
        [HttpPost("doi-mat-khau")]
        [JwtAuthorize(Permission = Permissions.AuthPasswordChange)]
        public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauRequest request)
        {
            var res = await _service.DoiMatKhauAsync(CurrentUserId.Value, request);
            var access = _rbacService.GetUserAccess(res.TaiKhoanId, res.VaiTro);
            res.Roles = access.Roles;
            res.Permissions = access.Permissions;
            res.AccessToken = JwtTokenHelper.GenerateToken(
                res.TaiKhoanId, res.HoTen, res.Email, res.VaiTro, res.ExpiresAt,
                res.PasswordStamp, res.TokenVersion, res.Roles, res.Permissions);
            return OkApi(res, "Đổi mật khẩu thành công.");
        }

        // UC-05: PUT /api/xac-thuc/cap-nhat-cau-hoi-bao-mat
        [HttpPut("cap-nhat-cau-hoi-bao-mat")]
        [JwtAuthorize(Permission = Permissions.AuthSecurityQuestionUpdate)]
        public async Task<IActionResult> CapNhatCauHoiBaoMat([FromBody] CapNhatCauHoiBaoMatRequest request)
        {
            await _service.CapNhatCauHoiBaoMatAsync(CurrentUserId.Value, request);
            return OkApi<object>(null, "Cập nhật câu hỏi bảo mật thành công.");
        }
    }
}
