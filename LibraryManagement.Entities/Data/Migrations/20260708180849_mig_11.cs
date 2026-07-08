using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig_11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Borrowings",
                table: "Borrowings");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("27a75600-5720-4f30-a11b-78c3e985b1e3"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("4a529119-e40e-4e5b-b655-59fdb2dd30ef"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("94d86dce-281b-4b5c-8524-973310e3df96"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("a687a7ca-a6aa-4964-bbca-d46ac2a63595"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("cd13f4ff-3ac6-425d-a363-69320f4e56b7"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Borrowings",
                table: "Borrowings",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "b1d8b27b-07b3-4916-80b1-7ea0f28bbe00", "AQAAAAIAAYagAAAAEFKaWohwzAsgrFOjdnPwWkps9C3dXxvXdFBYj2nxYXYthicNIyFT4Iu/CnmS7pFtzA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "140e7f76-49cc-4f50-804e-ca99c3345f6f", "AQAAAAIAAYagAAAAECexEsGf9kD5eJH0jjptGYgfaYfJ/QX7oF9GSuAEPwncJ2oXk9ZJg50XGWBQnMCGOw==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("14116006-67e1-4a1a-9b78-3604977cb5dc"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("048e87ac-f80d-4b18-a5b8-bb5cb7e2a2de"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("b5d433e6-ef81-4af3-91a0-d2f91ff8e564"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("6653a581-209d-447c-ac7d-b1be91bbd6e2"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("f398eeac-9c7b-4413-a938-41454b9463d6"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7533), new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7539) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7553), new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7554) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7563), new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7564) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7575), new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7576) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7582), new DateTime(2026, 7, 8, 18, 8, 48, 490, DateTimeKind.Utc).AddTicks(7583) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("858da525-c481-43c8-b8db-d7f21867a301"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("8c409269-e822-4c38-a07c-e1e7e10ba574"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("94765625-ab5c-4954-b7e8-b6ef99292d20"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("b59973e1-8825-4808-beb9-225f7fe9e118"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("bc1f6fed-f150-4f08-9dc6-7a0101c045a7"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BookId",
                table: "Borrowings",
                column: "BookId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Borrowings",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_BookId",
                table: "Borrowings");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("858da525-c481-43c8-b8db-d7f21867a301"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("8c409269-e822-4c38-a07c-e1e7e10ba574"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("94765625-ab5c-4954-b7e8-b6ef99292d20"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("b59973e1-8825-4808-beb9-225f7fe9e118"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("bc1f6fed-f150-4f08-9dc6-7a0101c045a7"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Borrowings",
                table: "Borrowings",
                columns: new[] { "BookId", "UserId", "Id" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "7814788e-4f57-4d3e-a27c-5ee909531d5f", "AQAAAAIAAYagAAAAEAUoDEsdi1M3RqeC2IwW6CTfdJLBWkE4G1WNR7vj2gnuZqkKDJ4vZ8HtfvsDAV5Vxw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "52be962f-cb9f-4602-afee-e056138d8f4f", "AQAAAAIAAYagAAAAECyPmcCrlrfWARqqeDGqQExZjUxDM/BN6x7NGJhr9s65sWPepPqlMVIyWrxwCAN4bw==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("22b257a0-cca1-449e-b5b2-50dbb4ce68b5"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("17ff8446-cba7-4b68-8098-a4abe2d22717"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("f2c94051-7c55-4ac9-843d-2ad931a1ddfb"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("a23f2060-8ec5-463c-a4de-16a2f1711bb4"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("c14a89c4-1fd0-4bd0-b66e-091ba2284c58"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1635), new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1639) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1653), new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1654) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1664), new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1664) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1675), new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1676) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1691), new DateTime(2026, 7, 8, 18, 3, 22, 921, DateTimeKind.Utc).AddTicks(1692) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("27a75600-5720-4f30-a11b-78c3e985b1e3"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("4a529119-e40e-4e5b-b655-59fdb2dd30ef"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("94d86dce-281b-4b5c-8524-973310e3df96"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("a687a7ca-a6aa-4964-bbca-d46ac2a63595"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("cd13f4ff-3ac6-425d-a363-69320f4e56b7"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" }
                });
        }
    }
}
