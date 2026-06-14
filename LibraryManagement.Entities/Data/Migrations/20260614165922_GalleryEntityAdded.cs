using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.DataAccess.Data.Migrations
{
    /// <inheritdoc />
    public partial class GalleryEntityAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("09ae671f-ff64-4180-b940-3ef00b3d8ac4"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("29f7cfa0-6a56-42fa-9c88-837dcf5e7d59"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("322c5670-bb95-44a1-b1e6-3df23a1537c9"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("43dcb25e-4bf4-4cae-99d3-627c4dab274a"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("6e805d17-4d36-4f41-9f07-797bdef37096"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("978a05b2-c16f-4b15-90be-977b0f0d0fb3"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("b3c0aa60-01de-4ba0-8532-50384cded635"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("c4665f4f-f62a-47d6-b2c4-0e7075a1c8c0"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("eb749bab-3dcd-4780-b398-08a5fd719d93"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("6c4c5d81-b2bd-4771-99c6-90fa65b1ca8d"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2332), new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2336) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2348), new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2349) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2358), new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2359) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2367), new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2368) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2377), new DateTime(2026, 6, 14, 16, 59, 18, 591, DateTimeKind.Utc).AddTicks(2377) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("2fe6e9a0-7b9f-4a8c-a879-4628f17679b9"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("6c9b371f-dc7a-47d2-9deb-560d5ac90b76"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("83a8f2df-3d6f-4d1d-a7d6-544512500130"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("935bc987-d030-44d5-a643-feec3e728e11"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("a5d32d84-3431-4c0b-81af-1a773894f1ab"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("2fe6e9a0-7b9f-4a8c-a879-4628f17679b9"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("6c9b371f-dc7a-47d2-9deb-560d5ac90b76"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("83a8f2df-3d6f-4d1d-a7d6-544512500130"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("935bc987-d030-44d5-a643-feec3e728e11"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("a5d32d84-3431-4c0b-81af-1a773894f1ab"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("ba2e017b-af5e-4d63-b712-dc09f06a2572"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("37f9f989-3969-4723-9b87-dea238786808"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("0795b178-079f-4384-9f64-cecdcacd7d83"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("2b4432d1-5794-49bc-b1db-32db3156d74b"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("d20db939-0b22-4233-bedf-ff58fdc4e130"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8091), new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8096) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8106), new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8107) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8114), new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8115) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8125), new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8126) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8133), new DateTime(2026, 6, 13, 19, 4, 46, 108, DateTimeKind.Utc).AddTicks(8133) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("09ae671f-ff64-4180-b940-3ef00b3d8ac4"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("29f7cfa0-6a56-42fa-9c88-837dcf5e7d59"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("322c5670-bb95-44a1-b1e6-3df23a1537c9"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("43dcb25e-4bf4-4cae-99d3-627c4dab274a"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("6e805d17-4d36-4f41-9f07-797bdef37096"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" }
                });
        }
    }
}
