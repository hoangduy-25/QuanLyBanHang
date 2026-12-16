using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Infrastructure.Auth;
using QuanLyBanHang.Models.DTOs.Rbac;
using QuanLyBanHang.Models.Entities;
using QuanLyBanHang.Services.Exceptions;

namespace QuanLyBanHang.Services.Implementations
{
    public class RbacAuthorizationService
    {
        private readonly QuanLyBanHangDbContext _injectedDb;

        public RbacAuthorizationService()
        {
        }

        public RbacAuthorizationService(QuanLyBanHangDbContext db)
        {
            _injectedDb = db;
        }

        private async Task<T> WithDbAsync<T>(Func<QuanLyBanHangDbContext, Task<T>> action)
        {
            if (_injectedDb != null)
                return await action(_injectedDb);

            using (var db = new QuanLyBanHangDbContext())
            {
                return await action(db);
            }
        }

        private T WithDb<T>(Func<QuanLyBanHangDbContext, T> action)
        {
            if (_injectedDb != null)
                return action(_injectedDb);

            using (var db = new QuanLyBanHangDbContext())
            {
                return action(db);
            }
        }

        public UserAccessInfo GetUserAccess(int taiKhoanId, string fallbackRole)
        {
            try
            {
                var access = WithDb(db =>
                {
                    var roles = db.UserRoles.AsNoTracking()
                        .Where(ur => ur.TaiKhoanId == taiKhoanId)
                        .Select(ur => ur.Role.Name)
                        .Distinct()
                        .ToList();

                    if (!roles.Any())
                        return null;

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
                });

                if (access != null)
                    return access;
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
                await WithDbAsync(async db =>
                {
                    var role = await db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
                    if (role == null)
                        return 0;

                    bool exists = await db.UserRoles.AnyAsync(ur => ur.TaiKhoanId == taiKhoanId && ur.RoleId == role.Id);
                    if (!exists)
                    {
                        db.UserRoles.Add(new UserRole { TaiKhoanId = taiKhoanId, RoleId = role.Id });
                        await db.SaveChangesAsync();
                    }
                    return 0;
                });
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
                var result = await WithDbAsync(async db =>
                {
                    var roles = await db.Roles.AsNoTracking()
                        .Include(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
                        .OrderBy(r => r.Id)
                        .ToListAsync();

                    if (!roles.Any())
                        return null;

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
                });

                if (result != null)
                    return result;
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
                var result = await WithDbAsync(async db =>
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

                    return perms.Any() ? perms : null;
                });

                if (result != null)
                    return result;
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

            return await WithDbAsync(async db =>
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
            });
        }
    }
}
