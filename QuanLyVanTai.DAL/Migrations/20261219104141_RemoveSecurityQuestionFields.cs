using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyVanTai.DAL.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSecurityQuestionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SecurityAnswerHash",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "SecurityQuestion",
                table: "Accounts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SecurityAnswerHash",
                table: "Accounts",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecurityQuestion",
                table: "Accounts",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "SecurityAnswerHash", "SecurityQuestion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "SecurityAnswerHash", "SecurityQuestion" },
                values: new object[] { null, null });
        }
    }
}
