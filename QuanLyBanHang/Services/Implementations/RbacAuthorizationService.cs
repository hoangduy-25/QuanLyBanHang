using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using QuanLyBanHang.Data;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Models.DTOs.Rbac;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Services.Exceptions;

namespace QuanLyBanHang.Services.Implementations
{
    public class RbacAuthorizationService
    {
        public UserAccessInfo GetUserAccess(int taiKhoanId, string fallbackRole)
        {
            try
            {
                using (var db = new QuanLyBanHangDbContext())
                {
                    var roles = db.UserRoles.AsNoTracking()
                        .Where(ur => ur.TaiKhoanId == taiKhoanId)
                        .Select(ur => ur.Role.Name)
                        .Distinct()
                        .ToList();

                    if (roles.Any())
                    {
                        var perms = db.UserRoles.AsNoTracking()
                            .Where(ur => ur.TaiKhoanId == taiKhoanId)
                            .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Code))
                            .Distinct()
                            .OrderBy(c => c)
                            .ToList();

                        return new UserAccessInfo
                        {
                            TaiKhoanId = taiKhoanId,
                            Roles = roles,
                            Permissions = perms
                        };
                    }
                }
            }
            catch
            {
                // Nếu CSDL chưa chạy script RBAC_Migration.sql thì fallback sang catalog chuẩn theo VaiTro
            }

            var defaultRoles = string.IsNullOrWhiteSpace(fallbackRole)
                ? new List<string>()
                : new List<string> { fallbackRole.Trim() };

            return new UserAccessInfo
            {
                TaiKhoanId = taiKhoanId,
                Roles = defaultRoles,
                Permissions = RbacPermissionCatalog.GetDefaultPermissionsForRoles(defaultRoles)
            };
        }

        public bool UserHasPermission(int taiKhoanId, string fallbackRole, string requiredPermission)
        {
            if (string.IsNullOrWhiteSpace(requiredPermission))
                return true;

            var access = GetUserAccess(taiKhoanId, fallbackRole);
            return access.Permissions.Any(p =>
                string.Equals(p, requiredPermission.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public async Task TryAssignDefaultRoleAsync(int taiKhoanId, string roleName)
        {
            try
            {
                using (var db = new QuanLyBanHangDbContext())
                {
                    var role = await db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
                    if (role == null)
                        return;

                    bool exists = await db.UserRoles.AnyAsync(ur => ur.TaiKhoanId == taiKhoanId && ur.RoleId == role.Id);
                    if (!exists)
                    {
                        db.UserRoles.Add(new UserRole { TaiKhoanId = taiKhoanId, RoleId = role.Id });
                        await db.SaveChangesAsync();
                    }
                }
            }
            catch
            {
                // Bỏ qua an toàn nếu chưa chạy RBAC_Migration.sql
            }
        }

        public async Task<List<RoleWithPermissionsResponse>> GetAllRolesAsync()
        {
            try
            {
                using (var db = new QuanLyBanHangDbContext())
                {
                    var roles = await db.Roles.AsNoTracking()
                        .Include(r => r.RolePermissions.Select(rp => rp.Permission))
                        .OrderBy(r => r.Id)
                        .ToListAsync();

                    if (roles.Any())
                    {
                        return roles.Select(r => new RoleWithPermissionsResponse
                        {
                            Id = r.Id,
                            Name = r.Name,
                            Description = r.Description,
                            Permissions = r.RolePermissions
                                .Select(rp => rp.Permission.Code)
                                .OrderBy(c => c)
                                .ToList()
                        }).ToList();
                    }
                }
            }
            catch
            {
                // Fallback khi chưa chạy RBAC_Migration.sql
            }

            int idx = 1;
            return RbacPermissionCatalog.GetDefaultRoleMatrix()
                .Select(kv => new RoleWithPermissionsResponse
                {
                    Id = idx++,
                    Name = kv.Key,
                    Description = "Vai trò mặc định (" + kv.Key + ")",
                    Permissions = kv.Value.OrderBy(c => c).ToList()
                })
                .ToList();
        }

        public async Task<List<PermissionItemResponse>> GetAllPermissionsAsync()
        {
            try
            {
                using (var db = new QuanLyBanHangDbContext())
                {
                    var perms = await db.Permissions.AsNoTracking()
                        .OrderBy(p => p.Code)
                        .Select(p => new PermissionItemResponse
                        {
                            Id = p.Id,
                            Code = p.Code,
                            Description = p.Description
                        })
                        .ToListAsync();

                    if (perms.Any())
                        return perms;
                }
            }
            catch
            {
                // Fallback khi chưa chạy RBAC_Migration.sql
            }

            int idx = 1;
            return RbacPermissionCatalog.GetAllPermissionCodes()
                .Select(code => new PermissionItemResponse
                {
                    Id = idx++,
                    Code = code,
                    Description = code
                })
                .ToList();
        }

        public async Task<RoleWithPermissionsResponse> UpdateRolePermissionsAsync(int roleId, IEnumerable<string> permissionCodes)
        {
            var requested = (permissionCodes ?? Enumerable.Empty<string>())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            using (var db = new QuanLyBanHangDbContext())
            {
                var role = await db.Roles
                    .Include(r => r.RolePermissions)
                    .FirstOrDefaultAsync(r => r.Id == roleId);
                if (role == null)
                    throw new NotFoundException("Không tìm thấy vai trò (Role).");

                var matchedPermissions = await db.Permissions
                    .Where(p => requested.Contains(p.Code))
                    .ToListAsync();

                if (matchedPermissions.Count != requested.Count)
                {
                    var foundCodes = new HashSet<string>(matchedPermissions.Select(p => p.Code), StringComparer.OrdinalIgnoreCase);
                    var invalid = requested.Where(c => !foundCodes.Contains(c)).ToList();
                    throw new BadRequestException("Tồn tại mã quyền (Permission) không hợp lệ: " + string.Join(", ", invalid));
                }

                db.RolePermissions.RemoveRange(role.RolePermissions.ToList());
                foreach (var perm in matchedPermissions)
                {
                    db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = perm.Id });
                }

                await db.SaveChangesAsync();

                return new RoleWithPermissionsResponse
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    Permissions = matchedPermissions.Select(p => p.Code).OrderBy(c => c).ToList()
                };
            }
        }
    }
}
