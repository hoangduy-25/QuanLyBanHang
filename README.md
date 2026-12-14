# QuanLyBanHang-UI

[![CI Pipeline](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/ci.yml/badge.svg)](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/ci.yml)
[![CD Pipeline](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/cd.yml/badge.svg)](https://github.com/hoangduy-25/QuanLyBanHang/actions/workflows/cd.yml)

Hệ thống Quản lý Bán hàng Full-Stack (**ASP.NET Web API 2 / .NET Framework 4.7.2 + SQL Server + React 18 / TypeScript / Vite**), tích hợp kiểm thử tự động (xUnit + Newman/Postman), phân quyền **RBAC (Role-Based Access Control)** và quy trình **CI/CD** trên GitHub Actions.

---

## 1. Kiến trúc & Thư mục chính

- `QuanLyBanHang/` — Backend ASP.NET Web API 2 (.NET Framework 4.7.2), kết nối SQL Server qua **Entity Framework 6 (Code-First ánh xạ CSDL hiện có, kết hợp `Database.SqlQuery` cho `fn_BaoCaoTongQuan`)**, xác thực JWT + RBAC (`Infrastructure/Auth/`, `Services/Implementations/RbacAuthorizationService.cs`, `Controllers/Api/PhanQuyenController.cs`), đồng thời phục vụ SPA đã build tại `QuanLyBanHang/ClientApp/`.
- `client/` — Frontend React + TypeScript + Vite (`npm run build`, `npm run build:aspnet`), gồm giao diện khách hàng (`Storefront`) và cổng quản trị (`Portal`, bao gồm trang phân quyền RBAC `/portal/rbac`), kèm `Dockerfile` & `nginx.conf` để đóng gói container.
- `QuanLyBanHang.Tests/` — Bộ kiểm thử tự động bằng xUnit (Unit Test, Service Test, HttpPipeline Integration Test & RBAC Test).
- `QuanLyBanHang/Data/` — Script khởi tạo cơ sở dữ liệu mẫu (`SQL_QuanLyBanHang_DuLieuMau.sql`), cập nhật mật khẩu mẫu PBKDF2 (`CapNhat_MatKhau_Mau.sql`) và migration RBAC (`RBAC_Migration.sql`).
- `Postman/` — Bộ Postman Collection & Environment (`QuanLyBanHang.postman_collection.json`, `QuanLyBanHang.Local.postman_environment.json`) cho API Integration Test.
- `.github/workflows/` — Pipeline CI/CD (`ci.yml`, `cd.yml`).

---

## 2. Quy trình CI/CD (GitHub Actions)

### Continuous Integration ([`.github/workflows/ci.yml`](.github/workflows/ci.yml))
Kích hoạt khi `push` lên `main`, `develop`, `feat/**` hoặc khi mở `pull_request` vào `main`/`develop`:
1. **`frontend-ci` (`ubuntu-latest`)**: Cài dependencies bằng `npm ci` (cache npm), chạy `npx tsc --noEmit`, build Vite (`npm run build`), upload artifact `frontend-dist`.
2. **`backend-ci` (`windows-latest`)**: Restore NuGet packages (có cache), build Solution bằng MSBuild, chạy toàn bộ `QuanLyBanHang.Tests` bằng `dotnet test --no-build` kèm thu thập **XPlat Code Coverage** và upload artifact `backend-test-results`.
3. **`postman-and-sql-check` (`ubuntu-latest`)**: Kiểm tra cú pháp JSON của Postman Collection/Environment và sự tồn tại của các SQL script (`SQL_QuanLyBanHang_DuLieuMau.sql`, `RBAC_Migration.sql`).

### Continuous Deployment ([`.github/workflows/cd.yml`](.github/workflows/cd.yml))
Kích hoạt khi `push` vào `main` (hoặc chạy tay qua `workflow_dispatch`):
1. **`ci-frontend-verify` & `ci-backend-verify`**: Cổng kiểm tra bắt buộc (Quality Gate) trước khi đóng gói/deploy.
2. **`package-release-artifact` (`needs: [ci-frontend-verify, ci-backend-verify]`)**: Build SPA vào `QuanLyBanHang/ClientApp`, publish Web API Release bằng MSBuild, gộp `ClientApp/` vào gói publish và lưu artifact `QuanLyBanHang-Release`.
3. **`build-and-push-docker`**: Build Docker image từ `./client/Dockerfile`, đẩy lên **GitHub Container Registry (`ghcr.io`)** bằng `GITHUB_TOKEN`, và tùy chọn đẩy lên **Docker Hub** nếu đã cấu hình Secrets.
4. **`deploy-github-pages` *(tùy chọn)***: Chạy khi Repository Variable `ENABLE_GITHUB_PAGES=true`.
5. **`deploy-server-ssh` *(tùy chọn)***: Tự động deploy container qua SSH khi Repository Variable `ENABLE_SSH_DEPLOY=true` và đã cấu hình đủ Secrets (`SERVER_HOST`, `SERVER_USER`, `SERVER_SSH_KEY`).

---

## 3. Cấu hình GitHub Repository (Branch Protection & Secrets)

### Branch Protection cho nhánh `main`
Vào **Settings → Branches → Add branch protection rule** (`Branch name pattern: main`) và bật:
- **Require a pull request before merging**
- **Require status checks to pass before merging**, chọn các checks:
  - `Frontend CI (TypeScript + Vite)`
  - `Backend CI (.NET 4.7.2 + xUnit + RBAC)`
  - `Validate Postman & SQL Artifacts`

### Secrets & Variables trên GitHub
Vào **Settings → Secrets and variables → Actions**:

| Tên | Loại | Mục đích | Bắt buộc? |
|---|---|---|---|
| `GITHUB_TOKEN` | Built-in Secret | Push Docker image lên `ghcr.io` | Tự động có sẵn |
| `DOCKERHUB_USERNAME`, `DOCKERHUB_TOKEN` | Repository Secrets | Push thêm Docker image lên Docker Hub | Tùy chọn |
| `SERVER_HOST`, `SERVER_USER`, `SERVER_SSH_KEY` | Repository Secrets | Tự động SSH deploy frontend container lên VPS/Server | Tùy chọn |
| `ENABLE_GITHUB_PAGES` | Repository Variable | Đặt giá trị `true` nếu muốn publish frontend lên GitHub Pages | Tùy chọn |
| `ENABLE_SSH_DEPLOY` | Repository Variable | Đặt giá trị `true` để bật job `deploy-server-ssh` | Tùy chọn |

---

## 4. Hướng dẫn chạy Local & Migration Database

### Database & RBAC Migration
1. Mở SQL Server Management Studio (SSMS) kết nối tới `.\SQLEXPRESS`.
2. Chạy script khởi tạo dữ liệu mẫu: `QuanLyBanHang/Data/SQL_QuanLyBanHang_DuLieuMau.sql`.
3. Chạy script cập nhật mật khẩu mẫu PBKDF2: `QuanLyBanHang/Data/CapNhat_MatKhau_Mau.sql` (để đăng nhập bằng `Admin@123` / `User@123`).
4. Chạy script phân quyền RBAC: `QuanLyBanHang/Data/RBAC_Migration.sql` để tạo bảng `Roles`, `Permissions`, `RolePermissions`, `UserRoles` và seed dữ liệu mặc định.

### Frontend (`client/`)
```bash
cd client
npm ci
npm run dev          # Chạy dev server tại http://localhost:5173
npm run build        # Kiểm tra TypeScript + build Vite ra dist/
npm run build:aspnet # Build SPA vào QuanLyBanHang/ClientApp/
```

### Backend & Tests (MSBuild + xUnit)
```powershell
MSBuild.exe QuanLyBanHang.Tests\QuanLyBanHang.Tests.csproj /t:Build /p:Configuration=Debug /p:UseSharedCompilation=false
dotnet test QuanLyBanHang.Tests\QuanLyBanHang.Tests.csproj --no-build
```

### Docker Compose (Frontend Container)
```bash
docker compose up --build -d
# Truy cập giao diện tại http://localhost:8080
```
