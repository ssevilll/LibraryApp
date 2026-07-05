using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Languages_Books_BookId",
                table: "Languages");

            migrationBuilder.DropIndex(
                name: "IX_Languages_BookId",
                table: "Languages");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("13d59b33-4375-41f7-bc2f-2717ef5767f8"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("4ba8d3ef-39e3-4034-9fee-6b1c19017f15"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("eec8c297-4b25-44a5-97aa-24df16d42875"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("f26fbb9a-2438-42d8-a944-3a0d9e728254"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("f4d60e77-2503-4878-8b42-8be2ad382a67"));

            migrationBuilder.DropColumn(
                name: "BookId",
                table: "Languages");

            migrationBuilder.CreateTable(
                name: "Galleries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Galleries", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "2c7f914a-e6c6-4150-989c-c78300e63113", "AQAAAAIAAYagAAAAELRjgREReUq9RdiJCPX8KqQkn2DyIx6BgF+IIWkQw/Cpsgb2Sd0e+FXpdEmq2Dbftg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "0892e91c-2426-49c4-b0e6-46dbe3747da7", "AQAAAAIAAYagAAAAEEFL3n89e0rXWOclA1gxS+9bo4CAiGlar6tnk9K4PRXfImC9EYWJsLJJ1XY4EKdjbw==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("5632c0d6-6390-4e81-a2ba-44f1e16cb438"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("caecbd00-f192-4ad8-90ef-590415624f62"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("59853264-1571-448a-b7da-2ab1e5951eef"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("4c10d09c-bc33-4d31-a719-c398abc71718"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("9acba1f2-0560-41ee-8d20-04f7e0cf8da6"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9201), new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9207) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9219), new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9220) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9227), new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9228) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9238), new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9239) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9245), new DateTime(2026, 7, 5, 13, 8, 16, 677, DateTimeKind.Utc).AddTicks(9246) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("15f15df3-ae8e-407b-b579-4f104f37d873"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("86115565-6a8d-44fb-9b47-231785dfca7e"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("9fe72764-e83e-4fab-ba80-133bf371e02b"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" },
                    { new Guid("cb31d822-613d-4732-9d53-7a6cd20c33be"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("d59903a8-1eea-4aa8-a272-15ff1a56b75f"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Galleries");

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("15f15df3-ae8e-407b-b579-4f104f37d873"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("86115565-6a8d-44fb-9b47-231785dfca7e"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("9fe72764-e83e-4fab-ba80-133bf371e02b"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("cb31d822-613d-4732-9d53-7a6cd20c33be"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("d59903a8-1eea-4aa8-a272-15ff1a56b75f"));

            migrationBuilder.AddColumn<Guid>(
                name: "BookId",
                table: "Languages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "5746699d-6b48-4928-ae65-d7e28f18c6da", "AQAAAAIAAYagAAAAEIi7aiLp7ylC76fjKWcNu35B7gcESx83EkDhZ7Wb+AxUwj+EZMy2yzaaCuvLvlCRvA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "22222222-2222-2222-2222-222222222222",
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "bbaa9523-1731-4e94-b9c9-60d6b4d4664a", "AQAAAAIAAYagAAAAEADLan/wFa1bAdqt+whMbOgkQfTkVBL3ci8yhlnSd9MHOp8mMasTSKpRdhwubkMctw==" });

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("d5489fde-04ca-4414-8233-dcb2ca8b45ab"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("ec1e7354-4003-4d59-b28f-3a7691ec7e87"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), new Guid("88888888-8888-8888-8888-888888888888") },
                column: "Id",
                value: new Guid("2f9fa48d-05ac-440f-9709-35ca56fd4ad9"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("7c9fc2e2-5bab-414c-bee5-928aaee15045"));

            migrationBuilder.UpdateData(
                table: "BookLanguages",
                keyColumns: new[] { "BookId", "LanguageId" },
                keyValues: new object[] { new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), new Guid("66666666-6666-6666-6666-666666666666") },
                column: "Id",
                value: new Guid("33a31ae0-aff1-4012-96dc-8ac1285acc75"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6068), new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6076) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6086), new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6087) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6094), new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6095) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6102), new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6103) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6109), new DateTime(2026, 7, 5, 12, 20, 8, 692, DateTimeKind.Utc).AddTicks(6110) });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "BookId", "Url" },
                values: new object[,]
                {
                    { new Guid("13d59b33-4375-41f7-bc2f-2717ef5767f8"), new Guid("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), "/images/steve_jobs_back.jpg" },
                    { new Guid("4ba8d3ef-39e3-4034-9fee-6b1c19017f15"), new Guid("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), "/images/foundation_back.jpg" },
                    { new Guid("eec8c297-4b25-44a5-97aa-24df16d42875"), new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "/images/hp1_back.jpg" },
                    { new Guid("f26fbb9a-2438-42d8-a944-3a0d9e728254"), new Guid("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), "/images/orient_express_back.jpg" },
                    { new Guid("f4d60e77-2503-4878-8b42-8be2ad382a67"), new Guid("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), "/images/history_of_time_back.jpg" }
                });

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"),
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"),
                column: "BookId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "BookId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Languages_BookId",
                table: "Languages",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_Languages_Books_BookId",
                table: "Languages",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id");
        }
    }
}
