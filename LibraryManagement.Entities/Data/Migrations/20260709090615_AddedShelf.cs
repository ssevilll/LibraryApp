using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedShelf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("4c6ae721-0111-4235-98f0-aea8794d8814"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("5364358e-6010-4af5-93e3-cf5e7b9c2eee"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("7d7341df-3000-41ad-8787-8d35e99cbc78"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("b55aac9a-47d2-4ab7-856d-9c16e413651f"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("fd340043-85e0-40d8-8d22-1afda8351e2b"));

            migrationBuilder.CreateTable(
                name: "Shelves",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shelves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shelves_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShelfBooks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShelfId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShelfBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShelfBooks_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShelfBooks_Shelves_ShelfId",
                        column: x => x.ShelfId,
                        principalTable: "Shelves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "2875d85d-3728-4bcb-9bda-b82bc06b2777", "AQAAAAIAAYagAAAAEMlga9iPGfADbnBROxOnMnFuHJ6GbrXaIlUFEMTS9NH6sAgOgFckD3OT4dW4LvUWVQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "1acfd542-62c1-45c7-9b14-fee5410777cf", "AQAAAAIAAYagAAAAEAYA7byi/FzCURFqk40R/b6kTuztaXcMXsqOVu1K15NWCufDNLHuCZ/r1RpivA0UUw==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("a4a3fa57-d6ce-45a1-bef4-cc8edfc563b5"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("84da7fa3-95be-4554-8221-2bf617798554"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("360ce352-a2f7-4269-aa2a-9c185401cd0f"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("fdba3792-21fb-4d4d-8b6b-dfb19fc3622b"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("5c513a28-c429-4a99-96ee-3e1b37be27d3"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8834), new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8851), new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8852) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8864), new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8864) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8876), new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8876) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8941), new DateTime(2026, 7, 9, 9, 6, 14, 757, DateTimeKind.Utc).AddTicks(8942) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("0db105f3-a015-4e9f-9cbb-58886c03cc0c"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("4afcd803-e64f-44fc-b9b6-620da6f7d058"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("9444c25c-b4bb-4c7c-ba67-9b1f2bcc0a21"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("968e27f6-61cc-4c8e-82a3-0aa99d306f0b"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("96e26fa7-ab57-4f26-b03d-08ba1a74d09b"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShelfBooks_BookId",
                table: "ShelfBooks",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_ShelfBooks_ShelfId",
                table: "ShelfBooks",
                column: "ShelfId");

            migrationBuilder.CreateIndex(
                name: "IX_Shelves_AppUserId",
                table: "Shelves",
                column: "AppUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShelfBooks");

            migrationBuilder.DropTable(
                name: "Shelves");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("0db105f3-a015-4e9f-9cbb-58886c03cc0c"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("4afcd803-e64f-44fc-b9b6-620da6f7d058"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("9444c25c-b4bb-4c7c-ba67-9b1f2bcc0a21"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("968e27f6-61cc-4c8e-82a3-0aa99d306f0b"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("96e26fa7-ab57-4f26-b03d-08ba1a74d09b"));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "b7f7390c-7afb-4dc7-82b7-2f0226d5955c", "AQAAAAIAAYagAAAAEPaVMk3NMTVbVwiwlAkkHNn+NcBDtOwb3g9WU2XlOaNu+N/xbN203TTEaAqQaM/I4A==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "155de558-f5da-452b-a617-976a16d228df", "AQAAAAIAAYagAAAAEEvFmFgb0y/88MYxQTtURXXuTHnxed0MAHKgac0S+piOdgt7h9R9cMiy8VispB/vNg==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("e6854d4c-991b-4b42-ab60-2f877c8515da"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("9f894c96-31ba-484e-bda2-33080e5864ed"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("281c95e0-718d-4730-83e4-39e2d54e4e12"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("ab3a386b-f83b-4226-9ebf-e230a32e786f"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("d72f305e-bc7b-4962-98f3-58e9b49ae649"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4810), new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4814) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4823), new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4824) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4831), new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4831) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4838), new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4839) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4845), new DateTime(2026, 7, 9, 8, 6, 6, 163, DateTimeKind.Utc).AddTicks(4846) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("4c6ae721-0111-4235-98f0-aea8794d8814"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("5364358e-6010-4af5-93e3-cf5e7b9c2eee"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("7d7341df-3000-41ad-8787-8d35e99cbc78"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("b55aac9a-47d2-4ab7-856d-9c16e413651f"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("fd340043-85e0-40d8-8d22-1afda8351e2b"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" }
                });
        }
    }
}
