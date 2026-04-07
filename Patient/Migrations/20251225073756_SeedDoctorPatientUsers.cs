using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Patient.Migrations
{
    /// <inheritdoc />
    public partial class SeedDoctorPatientUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "6bde29c6-f6bc-4b5d-91f8-81a50f40bbfc", "3948ef47-f5de-4b8e-925e-72f0a928d2f7" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6bde29c6-f6bc-4b5d-91f8-81a50f40bbfc");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3948ef47-f5de-4b8e-925e-72f0a928d2f7");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "05534cd4-cf2d-4a38-b55a-eb8d8a72af91", null, "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "d0000000-0000-0000-0000-000000000010", 0, null, "105d9c9e-aca2-41e3-bc80-e182ae5a3b8e", "dr.ngothilinh@vmed.com", true, null, null, false, null, "DR.NGOTHILINH@VMED.COM", "DR.NGOTHILINH@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "639ed4c7-87fd-4f98-8c81-47cd98779af3", false, "dr.ngothilinh@vmed.com" },
                    { "d1000000-0000-0000-0000-000000000001", 0, null, "47f3efe2-edcc-4e54-9f1f-842b3ef1d90f", "dr.nguyenvanminh@vmed.com", true, null, null, false, null, "DR.NGUYENVANMINH@VMED.COM", "DR.NGUYENVANMINH@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "4f465089-730a-4013-8397-a818c45bf15a", false, "dr.nguyenvanminh@vmed.com" },
                    { "d2000000-0000-0000-0000-000000000002", 0, null, "88ddcaa1-2c40-4b81-80b4-9dfb3567d24f", "dr.tranthihuong@vmed.com", true, null, null, false, null, "DR.TRANTHIHUONG@VMED.COM", "DR.TRANTHIHUONG@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "ff0bb612-ebde-4eb6-9d90-321acda53f49", false, "dr.tranthihuong@vmed.com" },
                    { "d3000000-0000-0000-0000-000000000003", 0, null, "c161636b-98b2-401b-b907-31ae8f150e25", "dr.levantuan@vmed.com", true, null, null, false, null, "DR.LEVANTUAN@VMED.COM", "DR.LEVANTUAN@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "a8c8e415-b780-4e3e-8229-dd36a11b891a", false, "dr.levantuan@vmed.com" },
                    { "d4000000-0000-0000-0000-000000000004", 0, null, "91b27b75-abee-4697-86c7-1f5685c7b54f", "dr.phamthilan@vmed.com", true, null, null, false, null, "DR.PHAMTHILAN@VMED.COM", "DR.PHAMTHILAN@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "f15ab9d3-58d6-4f21-8f41-e8864f56a925", false, "dr.phamthilan@vmed.com" },
                    { "d5000000-0000-0000-0000-000000000005", 0, null, "383abc10-e2f9-40a4-afbb-3aa17995cc59", "dr.vothiha@vmed.com", true, null, null, false, null, "DR.VOTHIHA@VMED.COM", "DR.VOTHIHA@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "d54d637d-6ac6-4724-9aac-583cc20c58a1", false, "dr.vothiha@vmed.com" },
                    { "d6000000-0000-0000-0000-000000000006", 0, null, "d75f6b87-9b29-46ad-9b53-272a92b52410", "dr.hoangvandung@vmed.com", true, null, null, false, null, "DR.HOANGVANDUNG@VMED.COM", "DR.HOANGVANDUNG@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "adcdc9b0-1a7e-4f69-99e1-54178ad7d9eb", false, "dr.hoangvandung@vmed.com" },
                    { "d7000000-0000-0000-0000-000000000007", 0, null, "8656eb32-ed49-4e20-a7ad-5e18330d33d6", "dr.dangthithao@vmed.com", true, null, null, false, null, "DR.DANGTHITHAO@VMED.COM", "DR.DANGTHITHAO@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "31a27c6f-164a-49ea-8635-b40267eba04c", false, "dr.dangthithao@vmed.com" },
                    { "d8000000-0000-0000-0000-000000000008", 0, null, "2a1a3ed1-688f-403f-80fc-512b346fe7df", "dr.buithimai@vmed.com", true, null, null, false, null, "DR.BUITHIMAI@VMED.COM", "DR.BUITHIMAI@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "87db354c-a0d3-44ba-ba21-d94306ea115f", false, "dr.buithimai@vmed.com" },
                    { "d9000000-0000-0000-0000-000000000009", 0, null, "6bb459ca-f0dc-4f4b-a9c0-f8b7d1141dd0", "dr.vuvannam@vmed.com", true, null, null, false, null, "DR.VUVANNAM@VMED.COM", "DR.VUVANNAM@VMED.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "306b84a2-7546-4ed3-8d03-1b65e398d974", false, "dr.vuvannam@vmed.com" },
                    { "da565ffc-43eb-4fc5-b02f-25d6dd7ee9ec", 0, null, "f998ea51-dd73-415c-b297-93d6ae35df42", "admin@gmail.com", false, "admin", "admin", false, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", "1234567890", false, "a87152c6-acbe-464f-8ace-0980113fa588", false, "admin@gmail.com" },
                    { "p1000000-0000-0000-0000-000000000011", 0, null, "9b1cf197-3cf3-4c49-842c-2d151961c671", "nguyen.van.anh@gmail.com", true, null, null, false, null, "NGUYEN.VAN.ANH@GMAIL.COM", "NGUYEN.VAN.ANH@GMAIL.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "d03bff37-c801-4eed-8c16-e9d10a971e9e", false, "nguyen.van.anh@gmail.com" },
                    { "p2000000-0000-0000-0000-000000000012", 0, null, "ff6181eb-922e-4ba2-bfaf-5c95eed5dfdc", "tran.thi.binh@gmail.com", true, null, null, false, null, "TRAN.THI.BINH@GMAIL.COM", "TRAN.THI.BINH@GMAIL.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "aaddbed1-44cf-4026-ada7-607a0dcb5bf7", false, "tran.thi.binh@gmail.com" },
                    { "p3000000-0000-0000-0000-000000000013", 0, null, "81df03fe-c065-47a4-88c5-b47892f4b2e7", "le.van.cuong@gmail.com", true, null, null, false, null, "LE.VAN.CUONG@GMAIL.COM", "LE.VAN.CUONG@GMAIL.COM", "AQAAAAIAAYagAAAAEDwKhAUKvW6VzF7uN7Z0Z3K5qN8vP9qX6vM8fE4lN2kJ7wL9pR3sT1vU8xY4zA==", null, false, "7ac69767-38d0-4e8b-ba8c-aa12c2518bfe", false, "le.van.cuong@gmail.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "05534cd4-cf2d-4a38-b55a-eb8d8a72af91", "da565ffc-43eb-4fc5-b02f-25d6dd7ee9ec" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "05534cd4-cf2d-4a38-b55a-eb8d8a72af91", "da565ffc-43eb-4fc5-b02f-25d6dd7ee9ec" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d0000000-0000-0000-0000-000000000010");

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

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d4000000-0000-0000-0000-000000000004");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d5000000-0000-0000-0000-000000000005");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d6000000-0000-0000-0000-000000000006");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d7000000-0000-0000-0000-000000000007");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d8000000-0000-0000-0000-000000000008");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d9000000-0000-0000-0000-000000000009");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "p1000000-0000-0000-0000-000000000011");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "p2000000-0000-0000-0000-000000000012");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "p3000000-0000-0000-0000-000000000013");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "05534cd4-cf2d-4a38-b55a-eb8d8a72af91");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "da565ffc-43eb-4fc5-b02f-25d6dd7ee9ec");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "6bde29c6-f6bc-4b5d-91f8-81a50f40bbfc", null, "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3948ef47-f5de-4b8e-925e-72f0a928d2f7", 0, null, "e8f00121-898c-42ec-9db8-c4d817f90284", "admin@gmail.com", false, "admin", "admin", false, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEEIPISZyTG+Nl/0mZAYsPqq8trHkXnobM9GKivbb7ebunOP92/R7YuyVpJ41jnMhtw==", "1234567890", false, "205907e5-3aef-4591-8856-616ecb565274", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "6bde29c6-f6bc-4b5d-91f8-81a50f40bbfc", "3948ef47-f5de-4b8e-925e-72f0a928d2f7" });
        }
    }
}
