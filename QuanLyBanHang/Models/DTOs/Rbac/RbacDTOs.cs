using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyBanHang.Models.DTOs.Rbac
{
    public class UserAccessInfo
    {
        public UserAccessInfo()
        {
            Roles = new List<string>();
            Permissions = new List<string>();
        }

        public int TaiKhoanId { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Permissions { get; set; }
    }

    public class RoleWithPermissionsResponse
    {
        public RoleWithPermissionsResponse()
        {
            Permissions = new List<string>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Permissions { get; set; }
    }

    public class PermissionItemResponse
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class CapNhatRolePermissionsRequest
    {
        [Required(ErrorMessage = "Danh sách permission không được để trống.")]
        public List<string> Permissions { get; set; }
    }

    public class CapNhatUserRolesRequest
    {
        [Required(ErrorMessage = "Danh sách vai trò không được để trống.")]
        public List<string> Roles { get; set; }
    }
}
