using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using QuanLyBanHang.Models.Entities;

namespace QuanLyBanHang.Data.Configurations
{
    public class RoleConfiguration : EntityTypeConfiguration<Role>
    {
        public RoleConfiguration()
        {
            ToTable("Roles", "dbo");
            HasKey(x => x.Id);
            Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.Name).IsRequired().HasMaxLength(50).IsUnicode(true)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("UQ_Roles_Name") { IsUnique = true }));
            Property(x => x.Description).IsOptional().HasMaxLength(200).IsUnicode(true);
        }
    }

    public class PermissionConfiguration : EntityTypeConfiguration<Permission>
    {
        public PermissionConfiguration()
        {
            ToTable("Permissions", "dbo");
            HasKey(x => x.Id);
            Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.Code).IsRequired().HasMaxLength(100).IsUnicode(false)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("UQ_Permissions_Code") { IsUnique = true }));
            Property(x => x.Description).IsOptional().HasMaxLength(200).IsUnicode(true);
        }
    }

    public class RolePermissionConfiguration : EntityTypeConfiguration<RolePermission>
    {
        public RolePermissionConfiguration()
        {
            ToTable("RolePermissions", "dbo");
            HasKey(x => new { x.RoleId, x.PermissionId });

            HasRequired(x => x.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(x => x.RoleId)
                .WillCascadeOnDelete(true);

            HasRequired(x => x.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(x => x.PermissionId)
                .WillCascadeOnDelete(true);
        }
    }

    public class UserRoleConfiguration : EntityTypeConfiguration<UserRole>
    {
        public UserRoleConfiguration()
        {
            ToTable("UserRoles", "dbo");
            HasKey(x => new { x.TaiKhoanId, x.RoleId });

            HasRequired(x => x.TaiKhoan)
                .WithMany(t => t.UserRoles)
                .HasForeignKey(x => x.TaiKhoanId)
                .WillCascadeOnDelete(true);

            HasRequired(x => x.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(x => x.RoleId)
                .WillCascadeOnDelete(true);
        }
    }
}
