using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.DataAccess.Data.Migrations
{
    /// <inheritdoc />
    public partial class EntitiesAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomReservation_AspNetUsers_UserId",
                table: "RoomReservation");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomReservation_StudyRoom_StudyRoomId",
                table: "RoomReservation");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyRoom_Libraries_LibraryId",
                table: "StudyRoom");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudyRoom",
                table: "StudyRoom");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomReservation",
                table: "RoomReservation");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("61de869a-9da7-4e87-81e0-fcde2f75c523"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("7be999ac-e46a-4e98-8d79-19a2e8e645d6"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("80418cf3-cc77-42e5-aeb0-73f5b77e047d"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("a1a742de-9382-4fe1-8341-5d4ce0a70942"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("a80a1f57-d495-4380-81bd-3ed6276d7122"));

            migrationBuilder.RenameTable(
                name: "StudyRoom",
                newName: "StudyRooms");

            migrationBuilder.RenameTable(
                name: "RoomReservation",
                newName: "RoomReservations");

            migrationBuilder.RenameIndex(
                name: "IX_StudyRoom_LibraryId",
                table: "StudyRooms",
                newName: "IX_StudyRooms_LibraryId");

            migrationBuilder.RenameIndex(
                name: "IX_RoomReservation_UserId",
                table: "RoomReservations",
                newName: "IX_RoomReservations_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RoomReservation_StudyRoomId",
                table: "RoomReservations",
                newName: "IX_RoomReservations_StudyRoomId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudyRooms",
                table: "StudyRooms",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomReservations",
                table: "RoomReservations",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnnounceDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "4c7ef0b7-f22d-4aba-bbe0-b7d4c8e65bd3", "AQAAAAIAAYagAAAAEG4J+hMOJaLQzK6P8iRuO9O47wbmFsWsPPw70w5wDjjNaasjMyg+xloPEn+8zO7k3A==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "c2f87827-41de-49b2-89b1-948e168d8410", "AQAAAAIAAYagAAAAECKXxIHJBulPuwaTa9oMAWgyCJwtEPkZY9uunejERvofxVNTpX8b04i9g6Yq9RYf2g==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("1843a5db-f864-4f1c-8a85-ef4b089309d3"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("250c1110-60a0-4727-878d-76d180893c08"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("f11220a2-f930-4587-ab3e-f8494de428e6"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("b28d0f07-a87b-44f8-9be2-45ae96bf19a6"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("407c536f-1b93-4beb-bd3f-b30a1f155947"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1505), new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1516) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1529), new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1530) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1541), new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1542) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1552), new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1552) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1558), new DateTime(2026, 7, 3, 17, 22, 40, 261, DateTimeKind.Utc).AddTicks(1559) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("2524d957-3dc2-4116-821d-65a417518fde"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("4e64ee2b-e6e8-447f-b82b-56a49fcb2f61"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("741961c1-1bd2-4a6d-a1ac-6349905967d2"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("90f139aa-793e-486e-8e4c-48f3bb04b22f"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("c3e8607e-ff30-46f0-b473-b8609159e7e0"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_RoomReservations_AspNetUsers_UserId",
                table: "RoomReservations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomReservations_StudyRooms_StudyRoomId",
                table: "RoomReservations",
                column: "StudyRoomId",
                principalTable: "StudyRooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyRooms_Libraries_LibraryId",
                table: "StudyRooms",
                column: "LibraryId",
                principalTable: "Libraries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomReservations_AspNetUsers_UserId",
                table: "RoomReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomReservations_StudyRooms_StudyRoomId",
                table: "RoomReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyRooms_Libraries_LibraryId",
                table: "StudyRooms");

            migrationBuilder.DropTable(
                name: "Announcements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudyRooms",
                table: "StudyRooms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomReservations",
                table: "RoomReservations");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("2524d957-3dc2-4116-821d-65a417518fde"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("4e64ee2b-e6e8-447f-b82b-56a49fcb2f61"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("741961c1-1bd2-4a6d-a1ac-6349905967d2"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("90f139aa-793e-486e-8e4c-48f3bb04b22f"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("c3e8607e-ff30-46f0-b473-b8609159e7e0"));

            migrationBuilder.RenameTable(
                name: "StudyRooms",
                newName: "StudyRoom");

            migrationBuilder.RenameTable(
                name: "RoomReservations",
                newName: "RoomReservation");

            migrationBuilder.RenameIndex(
                name: "IX_StudyRooms_LibraryId",
                table: "StudyRoom",
                newName: "IX_StudyRoom_LibraryId");

            migrationBuilder.RenameIndex(
                name: "IX_RoomReservations_UserId",
                table: "RoomReservation",
                newName: "IX_RoomReservation_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RoomReservations_StudyRoomId",
                table: "RoomReservation",
                newName: "IX_RoomReservation_StudyRoomId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudyRoom",
                table: "StudyRoom",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomReservation",
                table: "RoomReservation",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "f6cb3a34-445e-4811-b963-c7f7fc7cd53d", "AQAAAAIAAYagAAAAEGL6L5FZEA4jWMxjQvgYn028ZgVIA6iPAlMNy+d0scnaVLjK2FFnZiGIcLGzR0dyqw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "129e2dba-e387-4c19-9aec-05b81b73a54d", "AQAAAAIAAYagAAAAEEF6MGusjSCkA0393qe+5JZSzxoAIGIKmofhuxlk4Z8vxrjcPneMWlwikgQA1SApRA==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("425bcc1a-23a0-4f28-95be-ca64c0cde596"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("29b79354-1911-4863-ae86-41cb684e4722"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("e847ab81-a727-45d3-8725-42f8d09a1902"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("e7981de5-29cb-48a1-ad12-cf0dded53a9e"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("3cd38dce-03d0-4553-a0f0-1ee3899f004c"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8597), new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8609) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8621), new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8622) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8631), new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8632) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8641), new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8642) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8650), new DateTime(2026, 6, 28, 19, 3, 45, 849, DateTimeKind.Utc).AddTicks(8650) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("61de869a-9da7-4e87-81e0-fcde2f75c523"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("7be999ac-e46a-4e98-8d79-19a2e8e645d6"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("80418cf3-cc77-42e5-aeb0-73f5b77e047d"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("a1a742de-9382-4fe1-8341-5d4ce0a70942"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("a80a1f57-d495-4380-81bd-3ed6276d7122"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_RoomReservation_AspNetUsers_UserId",
                table: "RoomReservation",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomReservation_StudyRoom_StudyRoomId",
                table: "RoomReservation",
                column: "StudyRoomId",
                principalTable: "StudyRoom",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudyRoom_Libraries_LibraryId",
                table: "StudyRoom",
                column: "LibraryId",
                principalTable: "Libraries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
