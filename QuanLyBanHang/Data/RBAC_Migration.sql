-- =============================================================================
-- NÂNG CẤP PHÂN QUYỀN RBAC CHUẨN (Role-Based Access Control theo Permission)
-- Phù hợp tài liệu hướng dẫn RBAC: Roles, Permissions, RolePermissions, UserRoles
-- Chạy bổ sung (idempotent) trên CSDL QuanLyBanHang hiện có — không làm mất dữ liệu.
-- =============================================================================
USE QuanLyBanHang;
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE,
        Description NVARCHAR(200) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permissions (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Permissions PRIMARY KEY,
        Code VARCHAR(100) NOT NULL CONSTRAINT UQ_Permissions_Code UNIQUE,
        Description NVARCHAR(200) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RolePermissions (
        RoleId INT NOT NULL CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY REFERENCES dbo.Roles(Id) ON DELETE CASCADE,
        PermissionId INT NOT NULL CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY REFERENCES dbo.Permissions(Id) ON DELETE CASCADE,
        CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId)
    );
END;
GO

IF OBJECT_ID(N'dbo.UserRoles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserRoles (
        TaiKhoanId INT NOT NULL CONSTRAINT FK_UserRoles_TaiKhoan FOREIGN KEY REFERENCES dbo.TaiKhoan(Id) ON DELETE CASCADE,
        RoleId INT NOT NULL CONSTRAINT FK_UserRoles_Roles FOREIGN KEY REFERENCES dbo.Roles(Id) ON DELETE CASCADE,
        CONSTRAINT PK_UserRoles PRIMARY KEY (TaiKhoanId, RoleId)
    );
END;
GO

-- 1. Seed 3 Roles chuẩn
MERGE dbo.Roles AS target
USING (VALUES
    (N'KhachHang', N'Khách hàng mua sắm trực tuyến (Least Privilege)'),
    (N'NhanVien',  N'Nhân viên xử lý đơn hàng & phản hồi đánh giá'),
    (N'QuanLy',    N'Quản lý cửa hàng toàn quyền danh mục, kho, mã giảm giá, báo cáo, RBAC')
) AS src (Name, Description)
ON target.Name = src.Name
WHEN NOT MATCHED THEN
    INSERT (Name, Description) VALUES (src.Name, src.Description);
GO

-- 2. Seed Permissions theo quy ước tainguyen.hanhdong
MERGE dbo.Permissions AS target
USING (VALUES
    ('auth.logout',                   N'Đăng xuất và thu hồi phiên JWT'),
    ('auth.password.change',          N'Đổi mật khẩu tài khoản hiện tại'),
    ('auth.security_question.update', N'Cập nhật câu hỏi bảo mật'),
    ('profile.view',                  N'Xem hồ sơ cá nhân'),
    ('profile.edit',                  N'Cập nhật hồ sơ cá nhân'),
    ('upload.image',                  N'Tải lên hình ảnh'),
    ('accounts.view',                 N'Xem và tìm kiếm danh sách tài khoản'),
    ('accounts.lock',                 N'Khóa, mở khóa và xem lịch sử khóa tài khoản khách hàng'),
    ('addresses.manage',              N'Quản lý sổ địa chỉ nhận hàng cá nhân'),
    ('categories.manage',             N'Thêm, sửa, xóa, ẩn/hiện danh mục sản phẩm'),
    ('products.create',               N'Thêm sản phẩm mới'),
    ('products.edit',                 N'Sửa thông tin sản phẩm'),
    ('products.delete',               N'Xóa sản phẩm'),
    ('products.visibility',           N'Ẩn hoặc hiện sản phẩm'),
    ('inventory.view',                N'Xem danh sách tồn kho'),
    ('inventory.import',              N'Nhập hàng tăng tồn kho'),
    ('inventory.adjust',              N'Điều chỉnh giảm tồn kho'),
    ('inventory.threshold',           N'Đặt ngưỡng cảnh báo tồn kho tối thiểu'),
    ('inventory.history',             N'Xem lịch sử biến động kho'),
    ('cart.manage',                   N'Quản lý giỏ hàng'),
    ('wishlist.manage',               N'Quản lý danh sách yêu thích'),
    ('checkout.execute',              N'Thực hiện quy trình đặt hàng'),
    ('orders.view',                   N'Xem danh sách và chi tiết đơn hàng'),
    ('orders.cancel',                 N'Hủy đơn hàng'),
    ('orders.track',                  N'Tra cứu hành trình đơn hàng'),
    ('orders.confirm',                N'Xác nhận duyệt đơn hàng mới'),
    ('orders.update_status',          N'Cập nhật trạng thái xử lý đơn hàng'),
    ('vouchers.create',               N'Tạo mã giảm giá mới'),
    ('vouchers.edit',                 N'Cập nhật mã giảm giá'),
    ('vouchers.delete',               N'Xóa hoặc ngừng áp dụng mã giảm giá'),
    ('reviews.create',                N'Gửi đánh giá sản phẩm đã mua'),
    ('reviews.edit',                  N'Chỉnh sửa đánh giá của mình'),
    ('reviews.like',                  N'Thích / bỏ thích đánh giá'),
    ('reviews.delete',                N'Xóa đánh giá'),
    ('reviews.reply',                 N'Trả lời / cập nhật phản hồi đánh giá'),
    ('reports.view',                  N'Xem báo cáo thống kê & phân tích'),
    ('reports.print',                 N'In báo cáo thống kê HTML'),
    ('rbac.manage',                   N'Quản lý vai trò và quyền hạn RBAC')
) AS src (Code, Description)
ON target.Code = src.Code
WHEN NOT MATCHED THEN
    INSERT (Code, Description) VALUES (src.Code, src.Description);
GO

-- 3. Gán RolePermissions chuẩn (Separation of Duties + Least Privilege)
DECLARE @RoleKH INT = (SELECT Id FROM dbo.Roles WHERE Name = N'KhachHang');
DECLARE @RoleNV INT = (SELECT Id FROM dbo.Roles WHERE Name = N'NhanVien');
DECLARE @RoleQL INT = (SELECT Id FROM dbo.Roles WHERE Name = N'QuanLy');

-- Quyền chung cho cả 3 Role đã đăng nhập
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id
FROM dbo.Roles r
CROSS JOIN dbo.Permissions p
WHERE p.Code IN ('auth.logout','auth.password.change','auth.security_question.update','profile.view','profile.edit','upload.image','orders.view','reviews.like')
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id);

-- Quyền riêng Khách hàng
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleKH, p.Id
FROM dbo.Permissions p
WHERE p.Code IN ('addresses.manage','cart.manage','wishlist.manage','checkout.execute','orders.cancel','orders.track','reviews.create','reviews.edit','reviews.delete')
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = @RoleKH AND rp.PermissionId = p.Id);

-- Quyền riêng Nhân viên
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleNV, p.Id
FROM dbo.Permissions p
WHERE p.Code IN ('orders.cancel','orders.confirm','orders.update_status','reviews.reply')
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = @RoleNV AND rp.PermissionId = p.Id);

-- Quyền riêng Quản lý
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT @RoleQL, p.Id
FROM dbo.Permissions p
WHERE p.Code IN (
    'accounts.view','accounts.lock',
    'categories.manage',
    'products.create','products.edit','products.delete','products.visibility',
    'inventory.view','inventory.import','inventory.adjust','inventory.threshold','inventory.history',
    'vouchers.create','vouchers.edit','vouchers.delete',
    'reviews.delete','reviews.reply',
    'reports.view','reports.print',
    'rbac.manage'
)
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId = @RoleQL AND rp.PermissionId = p.Id);

-- 4. Đồng bộ toàn bộ tài khoản hiện có vào UserRoles theo cột VaiTro
INSERT INTO dbo.UserRoles (TaiKhoanId, RoleId)
SELECT tk.Id, r.Id
FROM dbo.TaiKhoan tk
INNER JOIN dbo.Roles r ON r.Name = tk.VaiTro
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.UserRoles ur WHERE ur.TaiKhoanId = tk.Id AND ur.RoleId = r.Id
);
GO
