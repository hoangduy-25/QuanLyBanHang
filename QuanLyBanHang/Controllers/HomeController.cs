using System.IO;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace QuanLyBanHang.Controllers
{
    /// <summary>
    /// Điểm vào phục vụ bản build React SPA (ClientApp/index.html) khi chạy gộp 1 cổng,
    /// hoặc trang thông tin trạng thái API khi Frontend chạy tách riêng (Vercel/Render/Vite).
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet("/")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult Index()
        {
            var spaEntry = Path.Combine(_env.ContentRootPath, "ClientApp", "index.html");
            if (System.IO.File.Exists(spaEntry))
            {
                return PhysicalFile(spaEntry, "text/html; charset=utf-8");
            }

            var html = @"<!DOCTYPE html>
<html lang=""vi"">
<head>
  <meta charset=""utf-8"" />
  <title>HCShop Backend API (.NET 8)</title>
  <style>
    body { font-family: system-ui, -apple-system, sans-serif; background: #f8f9fa; color: #18181b; display: flex; align-items: center; justify-content: center; min-height: 100vh; margin: 0; padding: 24px; }
    .card { max-width: 560px; background: #fff; border: 1px solid #e4e4e7; border-radius: 16px; padding: 28px 32px; box-shadow: 0 4px 20px rgba(0,0,0,0.04); }
    h1 { margin: 0 0 8px; font-size: 20px; }
    p { color: #52525b; font-size: 14px; line-height: 1.6; }
    code { background: #f4f4f5; border-radius: 6px; font-family: Consolas, monospace; font-size: 13px; padding: 2px 6px; }
    a { color: #2563eb; text-decoration: none; font-weight: 600; }
  </style>
</head>
<body>
  <div class=""card"">
    <h1>HCShop Web API (.NET 8) đang hoạt động</h1>
    <p>Backend ASP.NET Core 8 (<code>/api/*</code>) đã sẵn sàng.</p>
    <p>Xem tài liệu API tương tác tại <a href=""/swagger"">/swagger</a> hoặc kiểm tra trạng thái tại <a href=""/health"">/health</a>.</p>
  </div>
</body>
</html>";

            return Content(html, "text/html", Encoding.UTF8);
        }
    }
}
