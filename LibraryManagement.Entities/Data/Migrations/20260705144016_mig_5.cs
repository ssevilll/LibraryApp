using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig_5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("14b17490-78d4-440c-8f64-5f1789c44487"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("c8fd623c-9a05-4cb1-ac8a-4b77b85f2b63"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("d9d42af9-9b07-4e70-8b18-d1223a22932b"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("e14623a4-86b4-4107-895e-861f6c4d0544"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("fe5fa21e-a0b0-493b-ad30-6d7502063c74"));

            migrationBuilder.CreateTable(
                name: "Amenity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomAmenities",
                columns: table => new
                {
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmenityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomAmenities", x => new { x.RoomId, x.AmenityId });
                    table.ForeignKey(
                        name: "FK_RoomAmenities_Amenity_AmenityId",
                        column: x => x.AmenityId,
                        principalTable: "Amenity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomAmenities_StudyRooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "StudyRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Amenity",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-1111-1111-1111-111111111111"), "Wi-Fi" },
                    { new Guid("bbbbbbbb-2222-2222-2222-222222222222"), "TV" },
                    { new Guid("cccccccc-3333-3333-3333-333333333333"), "WhiteBoard" },
                    { new Guid("dddddddd-4444-4444-4444-444444444444"), "Conditioner" },
                    { new Guid("eeeeeeee-5555-5555-5555-555555555555"), "Recording" }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "12356df8-339b-4bf5-a669-5d5fca4529ca", "AQAAAAIAAYagAAAAELLB1H5njKpDlkccXP+A5jU9+TRyDVHd24PaZixRLpJqpgUpY+xmV2diVZwvJEi+kg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "50e8f3d4-438b-4933-8d35-ba420ea6669a", "AQAAAAIAAYagAAAAEEEIdAMZqXMo943OXH5t+Ni2P/NC1KtllljiZstBlZipMuARoXLTHqTacsB6jptWmw==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("a499e2d2-5062-494c-8821-10ca30480181"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("8d6d33de-aaf1-4764-b9c8-8f26676964b2"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("e49e71e8-3632-4a4e-9081-11a42eba8b94"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("19bf569e-0f84-454f-87df-062a32da4d10"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("7b7166e9-729a-4993-a38f-3c560ec0227d"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3787), new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3793) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3806), new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3807) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3816), new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3824), new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3825) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3831), new DateTime(2026, 7, 5, 14, 40, 15, 815, DateTimeKind.Utc).AddTicks(3832) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("24927883-b222-4944-9d53-58498dbc71cd"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("2571da88-65cb-4d68-8ebf-5d9b1a3a94c9"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("57b8510c-7155-4607-bf07-ca6f3e32a32f"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("8de11dca-e074-4fb6-9b41-49a2c4ab193b"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("cf6d62ad-03e4-4a23-a7a9-8c60214244da"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomAmenities_AmenityId",
                table: "RoomAmenities",
                column: "AmenityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoomAmenities");

            migrationBuilder.DropTable(
                name: "Amenity");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("24927883-b222-4944-9d53-58498dbc71cd"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("2571da88-65cb-4d68-8ebf-5d9b1a3a94c9"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("57b8510c-7155-4607-bf07-ca6f3e32a32f"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("8de11dca-e074-4fb6-9b41-49a2c4ab193b"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("cf6d62ad-03e4-4a23-a7a9-8c60214244da"));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "9e2f7324-2436-48e1-8a1e-f22cf24023c2", "AQAAAAIAAYagAAAAENS8W2qTs2RTnM9h+4p7hQPBecvpvimEbo3jAen00zcU1VRS7gBb7MJ3LlqiUPzDnw==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "120eb5fe-b39e-4bef-9f69-14c4fe57f10e", "AQAAAAIAAYagAAAAENY1et5DS1ZBJwU4F3MOnYAV8DldSciL9hduKe5JP2tzwSVAGaRX+QRPCOgO+48WhA==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("3f513fc7-10da-4563-9db2-ec68fe96f7f9"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("8e3976ad-6aef-4ebd-bff2-c875d0858567"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("325cbf6c-de90-4d8c-b367-cdc44c823d7b"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("460c12bc-22f7-4cce-8653-3d942bad46c3"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("52c55c42-b53f-4010-ba71-f13fa6fd0b32"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(355), new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(361) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(375), new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(376) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(386), new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(386) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(395), new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(396) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(404), new DateTime(2026, 7, 5, 13, 44, 2, 119, DateTimeKind.Utc).AddTicks(405) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("14b17490-78d4-440c-8f64-5f1789c44487"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("c8fd623c-9a05-4cb1-ac8a-4b77b85f2b63"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("d9d42af9-9b07-4e70-8b18-d1223a22932b"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("e14623a4-86b4-4107-895e-861f6c4d0544"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("fe5fa21e-a0b0-493b-ad30-6d7502063c74"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" }
                });
        }
    }
}
