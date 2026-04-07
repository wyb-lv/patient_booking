using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Patient.Migrations
{
    /// <inheritdoc />
    public partial class EnableIdentityOnPrimaryKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin000-0000-0000-0000-000000000000",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "ca704de8-6154-4dd6-918a-0e9fea2c6bdd", "AQAAAAIAAYagAAAAELusAEBXHF/v4GdFAuYyyAL3xbb9DK9fp/BluQ2FPNj4a7hvhGLOxDwULFu0BNJyrQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d1000000-0000-0000-0000-000000000001",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "1fb56df5-bdc8-4dc8-8c04-ff2d7cdc0603", "AQAAAAIAAYagAAAAELusAEBXHF/v4GdFAuYyyAL3xbb9DK9fp/BluQ2FPNj4a7hvhGLOxDwULFu0BNJyrQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d2000000-0000-0000-0000-000000000002",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "089417e7-958b-416a-81ba-8fc1e0ec0e55", "AQAAAAIAAYagAAAAELusAEBXHF/v4GdFAuYyyAL3xbb9DK9fp/BluQ2FPNj4a7hvhGLOxDwULFu0BNJyrQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d3000000-0000-0000-0000-000000000003",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "e7b7425c-4122-4288-82b4-e07a4e1b808e", "AQAAAAIAAYagAAAAELusAEBXHF/v4GdFAuYyyAL3xbb9DK9fp/BluQ2FPNj4a7hvhGLOxDwULFu0BNJyrQ==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin000-0000-0000-0000-000000000000",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "2833bd6a-20b7-44c5-ac9a-c849a15c79ea", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d1000000-0000-0000-0000-000000000001",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "5081612e-b0a6-4079-8f92-5bdb83270d9b", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d2000000-0000-0000-0000-000000000002",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "bab6181c-a4e6-4d33-ac66-4d844a97f8f0", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d3000000-0000-0000-0000-000000000003",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "37d3699a-2ef5-4ffd-bfb8-3447f2ed541b", "AQAAAAIAAYagAAAAEGxcVpnyEn4e2EFkFiKbN1THUd95KaFJwgF5PbS5upCpHcvL19owglCv568UD0UCKQ==" });
        }
    }
}
