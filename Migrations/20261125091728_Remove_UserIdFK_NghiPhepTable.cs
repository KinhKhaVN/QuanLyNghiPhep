using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class Remove_UserIdFK_NghiPhepTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NghiPhep_User_UserId",
                table: "NghiPhep");

            migrationBuilder.DropIndex(
                name: "IX_NghiPhep_UserId",
                table: "NghiPhep");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "NghiPhep");

            migrationBuilder.AddColumn<string>(
                name: "UserModelId",
                table: "NghiPhep",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NghiPhep_UserModelId",
                table: "NghiPhep",
                column: "UserModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_NghiPhep_User_UserModelId",
                table: "NghiPhep",
                column: "UserModelId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NghiPhep_User_UserModelId",
                table: "NghiPhep");

            migrationBuilder.DropIndex(
                name: "IX_NghiPhep_UserModelId",
                table: "NghiPhep");

            migrationBuilder.DropColumn(
                name: "UserModelId",
                table: "NghiPhep");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "NghiPhep",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_NghiPhep_UserId",
                table: "NghiPhep",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_NghiPhep_User_UserId",
                table: "NghiPhep",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
