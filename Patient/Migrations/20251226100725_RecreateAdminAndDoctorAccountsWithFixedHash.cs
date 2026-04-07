using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Patient.Migrations
{
    /// <inheritdoc />
    public partial class RecreateAdminAndDoctorAccountsWithFixedHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Delete user-role assignments for admin and doctor accounts only
            migrationBuilder.Sql(@"
                DELETE FROM AspNetUserRoles
                WHERE UserId IN (
                    SELECT u.Id FROM AspNetUsers u
                    INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
                    INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
                    WHERE r.Name IN ('Administrator', 'Doctor')
                )
            ");

            // Step 2: Delete DoctorSchedules that reference Doctors
            migrationBuilder.Sql(@"
                DELETE FROM DoctorSchedules
                WHERE DoctorId IN (
                    SELECT DoctorId FROM Doctors
                    WHERE UserId IN (
                        SELECT Id FROM AspNetUsers
                        WHERE Email LIKE 'dr.%@vmed.com'
                    )
                )
            ");

            // Step 3: Delete Appointments that reference Doctors
            migrationBuilder.Sql(@"
                DELETE FROM Appointments
                WHERE DoctorId IN (
                    SELECT DoctorId FROM Doctors
                    WHERE UserId IN (
                        SELECT Id FROM AspNetUsers
                        WHERE Email LIKE 'dr.%@vmed.com'
                    )
                )
            ");

            // Step 4: Delete TimeSlots that reference Doctors
            migrationBuilder.Sql(@"
                DELETE FROM TimeSlots
                WHERE DoctorId IN (
                    SELECT DoctorId FROM Doctors
                    WHERE UserId IN (
                        SELECT Id FROM AspNetUsers
                        WHERE Email LIKE 'dr.%@vmed.com'
                    )
                )
            ");

            // Step 5: Delete from Doctors table
            migrationBuilder.Sql(@"
                DELETE FROM Doctors
                WHERE UserId IN (
                    SELECT Id FROM AspNetUsers
                    WHERE Email LIKE 'dr.%@vmed.com'
                )
            ");

            // Step 6: Delete admin and doctor users only (keep patient users)
            migrationBuilder.Sql(@"
                DELETE FROM AspNetUsers
                WHERE Email LIKE 'dr.%@vmed.com' OR Email = 'admin@gmail.com'
            ");

            // Step 7: Delete old admin roles
            migrationBuilder.Sql("DELETE FROM AspNetRoles WHERE Id = '345d69c0-2c2e-45fa-9931-ae81570bdff9'");
            migrationBuilder.Sql("DELETE FROM AspNetRoles WHERE Id = '05534cd4-cf2d-4a38-b55a-eb8d8a72af91'");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "a0000000-0000-0000-0000-000000000000", null, "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "admin000-0000-0000-0000-000000000000", 0, null, "2833bd6a-20b7-44c5-ac9a-c849a15c79ea", "admin@gmail.com", true, "Admin", "System", false, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==", "0900000000", true, "ADMIN-SECURITY-STAMP-FIXED", false, "admin@gmail.com" },
                    { "d1000000-0000-0000-0000-000000000001", 0, null, "5081612e-b0a6-4079-8f92-5bdb83270d9b", "dr.nguyenvanminh@vmed.com", true, "Nguyễn Văn", "Minh", false, null, "DR.NGUYENVANMINH@VMED.COM", "DR.NGUYENVANMINH@VMED.COM", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==", "0901234567", true, "DOCTOR1-SECURITY-STAMP-FIXED", false, "dr.nguyenvanminh@vmed.com" },
                    { "d2000000-0000-0000-0000-000000000002", 0, null, "bab6181c-a4e6-4d33-ac66-4d844a97f8f0", "dr.tranthihuong@vmed.com", true, "Trần Thị", "Hương", false, null, "DR.TRANTHIHUONG@VMED.COM", "DR.TRANTHIHUONG@VMED.COM", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==", "0902345678", true, "DOCTOR2-SECURITY-STAMP-FIXED", false, "dr.tranthihuong@vmed.com" },
                    { "d3000000-0000-0000-0000-000000000003", 0, null, "37d3699a-2ef5-4ffd-bfb8-3447f2ed541b", "dr.lequangdung@vmed.com", true, "Lê Quang", "Dũng", false, null, "DR.LEQUANGDUNG@VMED.COM", "DR.LEQUANGDUNG@VMED.COM", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==", "0903456789", true, "DOCTOR3-SECURITY-STAMP-FIXED", false, "dr.lequangdung@vmed.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "a0000000-0000-0000-0000-000000000000", "admin000-0000-0000-0000-000000000000" },
                    { "d0c70720-0000-0000-0000-000000000001", "d1000000-0000-0000-0000-000000000001" },
                    { "d0c70720-0000-0000-0000-000000000001", "d2000000-0000-0000-0000-000000000002" },
                    { "d0c70720-0000-0000-0000-000000000001", "d3000000-0000-0000-0000-000000000003" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "a0000000-0000-0000-0000-000000000000", "admin000-0000-0000-0000-000000000000" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "d0c70720-0000-0000-0000-000000000001", "d1000000-0000-0000-0000-000000000001" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "d0c70720-0000-0000-0000-000000000001", "d2000000-0000-0000-0000-000000000002" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "d0c70720-0000-0000-0000-000000000001", "d3000000-0000-0000-0000-000000000003" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a0000000-0000-0000-0000-000000000000");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin000-0000-0000-0000-000000000000");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d1000000-0000-0000-0000-000000000001");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d2000000-0000-0000-0000-000000000002");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d3000000-0000-0000-0000-000000000003");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "345d69c0-2c2e-45fa-9931-ae81570bdff9", null, "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "25434ce7-a5d7-45ec-9eff-28899998f17d", 0, null, "56a1fdee-8c28-4cb9-ad3f-0f32bad8847a", "admin@gmail.com", false, "admin", "admin", false, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEI9BunIVF+VAIGYMICDcccemRctlHQcQt8z8wsGBl9a3+4/7jKth+AIdzy75HRG6qQ==", "1234567890", false, "a01a831c-a84c-4c82-9d34-67c883e55978", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "345d69c0-2c2e-45fa-9931-ae81570bdff9", "25434ce7-a5d7-45ec-9eff-28899998f17d" });
        }
    }
}
