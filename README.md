# QuanLyBanHang-UI

[![CI Pipeline](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/ci.yml/badge.svg)](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/ci.yml)
[![CD Pipeline](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/cd.yml/badge.svg)](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/cd.yml)

Hệ thống Quản lý Bán hàng Full-Stack (**ASP.NET Core 8 Web API / .NET 8 + EF Core (SQL Server & PostgreSQL) + React 18 / TypeScript / Vite**), tích hợp kiểm thử tự động (xUnit + WebApplicationFactory + Postman), phân quyền **RBAC (Role-Based Access Control)**, đóng gói **Docker** và quy trình **CI/CD** trên GitHub Actions (deploy **Vercel** + **Render**).

---

## 1. Kiến trúc & Thư mục chính

- `QuanLyBanHang/` — Backend **ASP.NET Core 8 Web API** (`net8.0`), hỗ trợ kết nối **SQL Server** (`.\SQLEXPRESS`) hoặc **PostgreSQL** (`DATABASE_URL` / Render Managed Postgres) qua **Entity Framework Core 8**, xác thực JWT + RBAC (`Infrastructure/Auth/`, `Services/Implementations/RbacAuthorizationService.cs`, `Controllers/Api/PhanQuyenController.cs`), Swagger UI (`/swagger`), Health Check (`/health`), kèm `Dockerfile` chạy trên Linux.
- `client/` — Frontend React + TypeScript + Vite (`npm run build`, `npm run build:aspnet`), gồm giao diện khách hàng (`Storefront`) và cổng quản trị (`Portal`, bao gồm trang phân quyền RBAC `/portal/rbac`), kèm `Dockerfile`, `nginx.conf` và `vercel.json`.
- `QuanLyBanHang.Tests/` — Bộ kiểm thử tự động bằng xUnit + Moq + `WebApplicationFactory<Program>` (Unit Test, Service Test, HttpPipeline Integration Test & RBAC Test).
- `QuanLyBanHang/Data/` — Script khởi tạo SQL Server (`SQL_QuanLyBanHang_DuLieuMau.sql`, `CapNhat_MatKhau_Mau.sql`, `RBAC_Migration.sql`) và `DatabaseStartupHelper.cs` tự động tạo schema + seed dữ liệu mẫu khi chạy với PostgreSQL trên Render/Docker.
- `Postman/` — Bộ Postman Collection & Environment cho API Integration Test.
- `render.yaml` & `docker-compose.yml` — Cấu hình triển khai Full-Stack lên Render và Docker Compose cục bộ (`postgres` + `backend` + `frontend`).
- `.github/workflows/` — Pipeline CI/CD (`ci.yml`, `cd.yml`).

---

## 2. Quy trình CI/CD (GitHub Actions)

### Continuous Integration ([`.github/workflows/ci.yml`](.github/workflows/ci.yml))
Kích hoạt khi `push` lên `main`, `develop`, `feat/**` hoặc khi mở `pull_request` vào `main`/`develop`:
1. **`frontend-ci` (`ubuntu-latest`)**: Cài dependencies bằng `npm ci` (cache npm), chạy `npx tsc --noEmit`, build Vite (`npm run build`), upload artifact `frontend-dist`.
2. **`backend-ci` (`ubuntu-latest`)**: Restore & build `.NET 8`, chạy toàn bộ `QuanLyBanHang.Tests` bằng `dotnet test --no-build` kèm thu thập **XPlat Code Coverage** và upload artifact `backend-test-results`.
3. **`postman-and-sql-check` (`ubuntu-latest`)**: Kiểm tra cú pháp JSON của Postman Collection/Environment và sự tồn tại của các SQL script (`SQL_QuanLyBanHang_DuLieuMau.sql`, `RBAC_Migration.sql`).

### Continuous Deployment ([`.github/workflows/cd.yml`](.github/workflows/cd.yml))
Kích hoạt khi `push` vào `main` (hoặc chạy tay qua `workflow_dispatch`):
1. **`ci-frontend-verify` & `ci-backend-verify`**: Cổng kiểm tra bắt buộc (Quality Gate) trước khi đóng gói/deploy.
2. **`package-release-artifact` (`needs: [ci-frontend-verify, ci-backend-verify]`)**: Build SPA vào `QuanLyBanHang/ClientApp`, publish Web API `.NET 8` và lưu artifact `QuanLyBanHang-Release`.
3. **`build-and-push-docker`**: Build & push cả Docker image **Frontend** (`quanlybanhang-ui`) và **Backend** (`quanlybanhang-api`) lên **GitHub Container Registry (`ghcr.io`)** và tùy chọn lên **Docker Hub**.
4. **`deploy-vercel` *(tùy chọn)***: Deploy Frontend (`client/`, dùng `client/vercel.json`) lên **Vercel** khi `ENABLE_VERCEL_DEPLOY=true`.
5. **`deploy-render` *(tùy chọn)***: Trigger Deploy Hook trên **Render** (Backend Docker / Frontend Static) khi `ENABLE_RENDER_DEPLOY=true`.
6. **`deploy-github-pages` & `deploy-server-ssh` *(tùy chọn)***: Hỗ trợ GitHub Pages hoặc tự động deploy Docker Compose qua SSH.

---

## 3. Cấu hình GitHub Repository (Branch Protection & Secrets)

### Branch Protection cho nhánh `main`
Vào **Settings → Branches → Add branch protection rule** (`Branch name pattern: main`) và bật:
- **Require a pull request before merging**
- **Require status checks to pass before merging**, chọn các checks:
  - `Frontend CI (TypeScript + Vite)`
  - `Backend CI (.NET 8 + xUnit + RBAC)`
  - `Validate Postman & SQL Artifacts`

### Secrets & Variables trên GitHub
Vào **Settings → Secrets and variables → Actions**:

| Tên | Loại | Mục đích | Bắt buộc? |
|---|---|---|---|
| `GITHUB_TOKEN` | Built-in Secret | Push Docker image lên `ghcr.io` | Tự động có sẵn |
| `DOCKERHUB_USERNAME`, `DOCKERHUB_TOKEN` | Repository Secrets | Push thêm Docker image lên Docker Hub | Tùy chọn |
| `ENABLE_VERCEL_DEPLOY`, `VITE_API_BASE_URL` | Repository Variables | Bật job `deploy-vercel` & truyền URL Backend Render | Tùy chọn |
| `VERCEL_TOKEN`, `VERCEL_ORG_ID`, `VERCEL_PROJECT_ID` | Repository Secrets | Xác thực deploy Frontend lên Vercel | Tùy chọn |
| `ENABLE_RENDER_DEPLOY` | Repository Variable | Bật job `deploy-render` | Tùy chọn |
| `RENDER_BACKEND_DEPLOY_HOOK_URL`, `RENDER_FRONTEND_DEPLOY_HOOK_URL` | Repository Secrets | Deploy Hook để trigger Render khi merge `main` | Tùy chọn |
| `SERVER_HOST`, `SERVER_USER`, `SERVER_SSH_KEY`, `ENABLE_SSH_DEPLOY` | Secrets / Variable | Tự động SSH deploy Docker Compose lên VPS/Server | Tùy chọn |

---

## 4. Hướng dẫn chạy Local & Deploy Cloud (Vercel + Render)

### Chạy Local bằng .NET 8 CLI
```powershell
# Backend API (SQL Server .\SQLEXPRESS mặc định theo appsettings.json)
dotnet run --project QuanLyBanHang\QuanLyBanHang.csproj

# Chạy toàn bộ Unit Test, Integration Test & RBAC Test
dotnet test QuanLyBanHang.Tests\QuanLyBanHang.Tests.csproj --configuration Release
```

### Chạy Full-Stack bằng Docker Compose (PostgreSQL + .NET 8 API + React Nginx)
```bash
docker compose up --build -d
# Frontend: http://localhost:8080
# Backend API & Swagger: http://localhost:5000/swagger
```

### Deploy thực tế: Backend trên Render + Frontend trên Vercel
1. **Backend + DB trên Render**: Tạo Blueprint từ `render.yaml` (hoặc tạo Web Service Docker `rootDir: QuanLyBanHang` nối với Render PostgreSQL `DATABASE_URL`). Backend sẽ tự tạo bảng và seed dữ liệu mẫu khi khởi động lần đầu.
2. **Frontend trên Vercel**: Import repo với `Root Directory = client`, thêm biến môi trường `VITE_API_BASE_URL=https://<domain-backend-render>.onrender.com`.
3. **CORS trên Render Backend**: Thêm domain Vercel vào biến môi trường `AllowedCorsOrigins` của service `quanlybanhang-api` trên Render.
