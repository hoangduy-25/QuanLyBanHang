using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using QuanLyBanHang.Data;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Infrastructure.Filters;
using QuanLyBanHang.Repositories.Implementations;
using QuanLyBanHang.Repositories.Interfaces;
using QuanLyBanHang.Services.Implementations;
using QuanLyBanHang.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Render / Docker cung cấp PORT qua biến môi trường
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Cấu hình JWT Secret
JwtTokenHelper.Configure(builder.Configuration["JwtSecret"]);

// Cấu hình DbContext (SQL Server mặc định khi chạy local, hoặc PostgreSQL khi có DATABASE_URL / DatabaseProvider=Postgres)
var (connStr, usePostgres) = DatabaseStartupHelper.ResolveConnection(builder.Configuration);
QuanLyBanHangDbContext.DefaultConnectionString = connStr;
QuanLyBanHangDbContext.DefaultUsePostgres = usePostgres;

builder.Services.AddDbContext<QuanLyBanHangDbContext>(options =>
{
    if (usePostgres)
        options.UseNpgsql(connStr);
    else
        options.UseSqlServer(connStr);
});

// Đăng ký UnitOfWork, RBAC và toàn bộ Services qua DI
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<RbacAuthorizationService>();
builder.Services.AddScoped<IXacThucService, XacThucService>();
builder.Services.AddScoped<ITaiKhoanService, TaiKhoanService>();
builder.Services.AddScoped<IDiaChiService, DiaChiService>();
builder.Services.AddScoped<IDanhMucService, DanhMucService>();
builder.Services.AddScoped<ISanPhamService, SanPhamService>();
builder.Services.AddScoped<IKhoService, KhoService>();
builder.Services.AddScoped<IGioHangService, GioHangService>();
builder.Services.AddScoped<IDatHangService>(sp =>
    new DatHangService(sp.GetRequiredService<IUnitOfWork>(), sp.GetRequiredService<IGioHangService>()));
builder.Services.AddScoped<IDonHangService, DonHangService>();
builder.Services.AddScoped<IMaGiamGiaService, MaGiamGiaService>();
builder.Services.AddScoped<IDanhGiaService, DanhGiaService>();
builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();

// Controllers + NewtonsoftJson (giữ nguyên camelCase, ReferenceLoopHandling.Ignore) + Filters
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidateModelAttribute>();
    options.Filters.Add<GlobalExceptionFilterAttribute>();
}).AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind;
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// CORS cho Frontend (Vercel / Render / Vite dev server)
var allowedOriginsRaw = Environment.GetEnvironmentVariable("AllowedCorsOrigins")
    ?? builder.Configuration["AllowedCorsOrigins"]
    ?? "http://localhost:5173,http://127.0.0.1:5173,https://localhost:58586,http://localhost:58587,http://localhost:8080";
var allowedOrigins = new HashSet<string>(
    allowedOriginsRaw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
        .Select(o => o.Trim().TrimEnd('/')),
    StringComparer.OrdinalIgnoreCase);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AppCors", policy =>
    {
        if (allowedOrigins.Contains("*"))
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
            return;
        }

        policy.SetIsOriginAllowed(origin =>
        {
            if (string.IsNullOrWhiteSpace(origin))
                return false;

            var normalized = origin.Trim().TrimEnd('/');
            if (allowedOrigins.Contains(normalized))
                return true;

            if (Uri.TryCreate(normalized, UriKind.Absolute, out var uri))
            {
                if (string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(uri.Host, "127.0.0.1", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        })
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// Swagger / OpenAPI (phục vụ kiểm thử API theo tài liệu hướng dẫn)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "QuanLyBanHang API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT Bearer token"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Tự động khởi tạo schema + seed mẫu nếu dùng PostgreSQL (Render)
await DatabaseStartupHelper.InitializeIfPostgresAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "QuanLyBanHang API v1");
});

app.UseCors("AppCors");

var imagesDir = Path.Combine(app.Environment.ContentRootPath, "images");
if (Directory.Exists(imagesDir))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(imagesDir),
        RequestPath = "/images"
    });
}

var clientAppDir = Path.Combine(app.Environment.ContentRootPath, "ClientApp");
if (Directory.Exists(clientAppDir))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(clientAppDir),
        RequestPath = "/ClientApp"
    });
}

app.MapGet("/health", () => Results.Ok(new { status = "ok", runtime = ".NET 8" }));
app.MapControllers();

app.Run();

public partial class Program { }
