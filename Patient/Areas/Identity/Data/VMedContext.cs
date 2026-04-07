using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Patient.Areas.Identity.Data;

namespace VMed.Data;

public class VMedContext : IdentityDbContext<ApplicationUser>
{
    public VMedContext(DbContextOptions<VMedContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Define role IDs (fixed IDs for consistency)
        string id_role_admin = "a0000000-0000-0000-0000-000000000000";
        string id_role_doctor = "d0c70720-0000-0000-0000-000000000001";
        string id_role_patient = "d0c70720-0000-0000-0000-000000000002";

        // Seed roles
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = id_role_admin,
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR"
            },
            new IdentityRole
            {
                Id = id_role_doctor,
                Name = "Doctor",
                NormalizedName = "DOCTOR"
            },
            new IdentityRole
            {
                Id = id_role_patient,
                Name = "Patient",
                NormalizedName = "PATIENT"
            }
        );

        // Password hasher for seeding users
        var hasher = new PasswordHasher<ApplicationUser>();

        // Generate password hash for "123456" - using the hasher function
        string passwordHash = hasher.HashPassword(null, "123456");

        // Define user IDs (fixed IDs for consistency)
        string id_admin = "admin000-0000-0000-0000-000000000000";
        string id_doctor1 = "d1000000-0000-0000-0000-000000000001";
        string id_doctor2 = "d2000000-0000-0000-0000-000000000002";
        string id_doctor3 = "d3000000-0000-0000-0000-000000000003";

        // Seed Admin User
        builder.Entity<ApplicationUser>().HasData(
            new ApplicationUser
            {
                Id = id_admin,
                UserName = "admin@gmail.com",
                NormalizedUserName = "ADMIN@GMAIL.COM",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                SecurityStamp = "ADMIN-SECURITY-STAMP-FIXED",
                FirstName = "Admin",
                LastName = "System",
                PhoneNumber = "0900000000",
                PhoneNumberConfirmed = true
            }
        );

        // Seed Doctor Users
        builder.Entity<ApplicationUser>().HasData(
            new ApplicationUser
            {
                Id = id_doctor1,
                UserName = "dr.nguyenvanminh@vmed.com",
                NormalizedUserName = "DR.NGUYENVANMINH@VMED.COM",
                Email = "dr.nguyenvanminh@vmed.com",
                NormalizedEmail = "DR.NGUYENVANMINH@VMED.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                SecurityStamp = "DOCTOR1-SECURITY-STAMP-FIXED",
                FirstName = "Nguyễn Văn",
                LastName = "Minh",
                PhoneNumber = "0901234567",
                PhoneNumberConfirmed = true
            },
            new ApplicationUser
            {
                Id = id_doctor2,
                UserName = "dr.tranthihuong@vmed.com",
                NormalizedUserName = "DR.TRANTHIHUONG@VMED.COM",
                Email = "dr.tranthihuong@vmed.com",
                NormalizedEmail = "DR.TRANTHIHUONG@VMED.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                SecurityStamp = "DOCTOR2-SECURITY-STAMP-FIXED",
                FirstName = "Trần Thị",
                LastName = "Hương",
                PhoneNumber = "0902345678",
                PhoneNumberConfirmed = true
            },
            new ApplicationUser
            {
                Id = id_doctor3,
                UserName = "dr.lequangdung@vmed.com",
                NormalizedUserName = "DR.LEQUANGDUNG@VMED.COM",
                Email = "dr.lequangdung@vmed.com",
                NormalizedEmail = "DR.LEQUANGDUNG@VMED.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                SecurityStamp = "DOCTOR3-SECURITY-STAMP-FIXED",
                FirstName = "Lê Quang",
                LastName = "Dũng",
                PhoneNumber = "0903456789",
                PhoneNumberConfirmed = true
            }
        );

        // Seed User-Role Assignments
        builder.Entity<IdentityUserRole<string>>().HasData(
            // Admin role assignment
            new IdentityUserRole<string>
            {
                UserId = id_admin,
                RoleId = id_role_admin
            },
            // Doctor role assignments
            new IdentityUserRole<string>
            {
                UserId = id_doctor1,
                RoleId = id_role_doctor
            },
            new IdentityUserRole<string>
            {
                UserId = id_doctor2,
                RoleId = id_role_doctor
            },
            new IdentityUserRole<string>
            {
                UserId = id_doctor3,
                RoleId = id_role_doctor
            }
        );
    }
}
