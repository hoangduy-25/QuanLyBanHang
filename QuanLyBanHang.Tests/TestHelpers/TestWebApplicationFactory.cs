using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Tests.TestHelpers
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var descriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<QuanLyBanHangDbContext>)
                        || d.ServiceType == typeof(QuanLyBanHangDbContext))
                    .ToList();

                foreach (var d in descriptors)
                {
                    services.Remove(d);
                }

                services.AddDbContext<QuanLyBanHangDbContext>(options =>
                    options.UseInMemoryDatabase("QuanLyBanHangTestDb"));
            });
        }
    }
}
