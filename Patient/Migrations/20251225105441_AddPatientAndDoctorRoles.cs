using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Patient.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientAndDoctorRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Only insert Doctor and Patient roles if they don't exist
            // Don't delete or modify existing users
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Id = 'd0c70720-0000-0000-0000-000000000001')
                BEGIN
                    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
                    VALUES ('d0c70720-0000-0000-0000-000000000001', 'Doctor', 'DOCTOR', NULL)
                END

                IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Id = 'd0c70720-0000-0000-0000-000000000002')
                BEGIN
                    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
                    VALUES ('d0c70720-0000-0000-0000-000000000002', 'Patient', 'PATIENT', NULL)
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove Doctor and Patient roles if rolling back
            migrationBuilder.Sql(@"
                DELETE FROM AspNetUserRoles WHERE RoleId = 'd0c70720-0000-0000-0000-000000000001'
                DELETE FROM AspNetUserRoles WHERE RoleId = 'd0c70720-0000-0000-0000-000000000002'
                DELETE FROM AspNetRoles WHERE Id = 'd0c70720-0000-0000-0000-000000000001'
                DELETE FROM AspNetRoles WHERE Id = 'd0c70720-0000-0000-0000-000000000002'
            ");

            // Keep the rest of the Down method for reference but comment it out
            /*
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d0c70720-0000-0000-0000-000000000001");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d0c70720-0000-0000-0000-000000000002");

            */
        }
    }
}
