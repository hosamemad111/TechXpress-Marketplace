using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Buyonic.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddVendorRoleAndAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { 4, null, "Vendor", "VENDOR" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e1ec3f28-ef95-4e7d-ad27-286b595a07dc");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "36bf0752-6a5e-4e6c-9c50-c9a2c4d6ccf6");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "02ad05ba-19fa-49ad-aa58-6917855261f8");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName", "createdAt", "firstName", "isActive", "isDeleted", "lastName", "updatedAt" },
                values: new object[] { 4, 0, "f339f039-b298-4232-a4f4-e6256e5b0c3e", "admin@techxpress.com", false, false, null, "ADMIN@TECHXPRESS.COM", "ADMIN@TECHXPRESS.COM", "AQAAAAIAAYagAAAAEEKyGwLDN+tZyAFPQ74x6xZpmStNgyRKcAgi3Z6z5wmWv4MiPX3+Z0GFmd4Tj638Mw==", null, false, "a1b2c3d4-0004-0000-0000-000000000000", false, "admin@techxpress.com", new DateTime(2026, 6, 6, 10, 30, 0, 0, DateTimeKind.Utc), "TechXpress", true, false, "Admin", null });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 1, 4 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b0367570-5e45-40a0-9f1b-6d11b6a88a1c");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "1bcf7654-0437-4714-98fb-6eda5d9fa05f");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a2afcabd-d9f1-4a4a-abdb-006da65b9db8");
        }
    }
}
