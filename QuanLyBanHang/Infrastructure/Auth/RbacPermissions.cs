using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyBanHang.Infrastructure.Auth
{
    /// <summary>
    /// Danh mục Permission chuẩn theo quy ước "tainguyen.hanhdong" (theo Tài liệu hướng dẫn RBAC).
    /// </summary>
    public static class Permissions
    {
        public const string AuthLogout = "auth.logout";
        public const string AuthPasswordChange = "auth.password.change";
        public const string AuthSecurityQuestionUpdate = "auth.security_question.update";

        public const string ProfileView = "profile.view";
        public const string ProfileEdit = "profile.edit";
        public const string UploadImage = "upload.image";

        public const string AccountsView = "accounts.view";
        public const string AccountsLock = "accounts.lock";

        public const string AddressesManage = "addresses.manage";
        public const string CategoriesManage = "categories.manage";

        public const string ProductsCreate = "products.create";
        public const string ProductsEdit = "products.edit";
        public const string ProductsDelete = "products.delete";
        public const string ProductsVisibility = "products.visibility";

        public const string InventoryView = "inventory.view";
        public const string InventoryImport = "inventory.import";
        public const string InventoryAdjust = "inventory.adjust";
        public const string InventoryThreshold = "inventory.threshold";
        public const string InventoryHistory = "inventory.history";

        public const string CartManage = "cart.manage";
        public const string WishlistManage = "wishlist.manage";
        public const string CheckoutExecute = "checkout.execute";

        public const string OrdersView = "orders.view";
        public const string OrdersCancel = "orders.cancel";
        public const string OrdersTrack = "orders.track";
        public const string OrdersConfirm = "orders.confirm";
        public const string OrdersUpdateStatus = "orders.update_status";

        public const string VouchersCreate = "vouchers.create";
        public const string VouchersEdit = "vouchers.edit";
        public const string VouchersDelete = "vouchers.delete";

        public const string ReviewsCreate = "reviews.create";
        public const string ReviewsEdit = "reviews.edit";
        public const string ReviewsLike = "reviews.like";
        public const string ReviewsDelete = "reviews.delete";
        public const string ReviewsReply = "reviews.reply";

        public const string ReportsView = "reports.view";
        public const string ReportsPrint = "reports.print";

        public const string RbacManage = "rbac.manage";
    }

    public static class RbacPermissionCatalog
    {
        private static readonly string[] SharedPermissions =
        {
            Permissions.AuthLogout,
            Permissions.AuthPasswordChange,
            Permissions.AuthSecurityQuestionUpdate,
            Permissions.ProfileView,
            Permissions.ProfileEdit,
            Permissions.UploadImage,
            Permissions.OrdersView,
            Permissions.ReviewsLike
        };

        private static readonly Dictionary<string, string[]> DefaultRolePermissions =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "KhachHang",
                    SharedPermissions.Concat(new[]
                    {
                        Permissions.AddressesManage,
                        Permissions.CartManage,
                        Permissions.WishlistManage,
                        Permissions.CheckoutExecute,
                        Permissions.OrdersCancel,
                        Permissions.OrdersTrack,
                        Permissions.ReviewsCreate,
                        Permissions.ReviewsEdit,
                        Permissions.ReviewsDelete
                    }).ToArray()
                },
                {
                    "NhanVien",
                    SharedPermissions.Concat(new[]
                    {
                        Permissions.OrdersCancel,
                        Permissions.OrdersConfirm,
                        Permissions.OrdersUpdateStatus,
                        Permissions.ReviewsReply
                    }).ToArray()
                },
                {
                    "QuanLy",
                    SharedPermissions.Concat(new[]
                    {
                        Permissions.AccountsView,
                        Permissions.AccountsLock,
                        Permissions.CategoriesManage,
                        Permissions.ProductsCreate,
                        Permissions.ProductsEdit,
                        Permissions.ProductsDelete,
                        Permissions.ProductsVisibility,
                        Permissions.InventoryView,
                        Permissions.InventoryImport,
                        Permissions.InventoryAdjust,
                        Permissions.InventoryThreshold,
                        Permissions.InventoryHistory,
                        Permissions.VouchersCreate,
                        Permissions.VouchersEdit,
                        Permissions.VouchersDelete,
                        Permissions.ReviewsDelete,
                        Permissions.ReviewsReply,
                        Permissions.ReportsView,
                        Permissions.ReportsPrint,
                        Permissions.RbacManage
                    }).ToArray()
                }
            };

        public static List<string> GetDefaultPermissionsForRoles(IEnumerable<string> roles)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (roles != null)
            {
                foreach (var role in roles)
                {
                    if (!string.IsNullOrWhiteSpace(role) &&
                        DefaultRolePermissions.TryGetValue(role.Trim(), out var perms))
                    {
                        foreach (var p in perms)
                            set.Add(p);
                    }
                }
            }
            return set.OrderBy(x => x).ToList();
        }

        public static IReadOnlyDictionary<string, string[]> GetDefaultRoleMatrix()
        {
            return DefaultRolePermissions;
        }

        public static List<string> GetAllPermissionCodes()
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in DefaultRolePermissions)
            {
                foreach (var p in kv.Value)
                    set.Add(p);
            }
            return set.OrderBy(x => x).ToList();
        }
    }
}
