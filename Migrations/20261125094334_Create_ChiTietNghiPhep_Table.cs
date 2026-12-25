using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class Create_ChiTietNghiPhep_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "ChiTietNghiPhep",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    NghiPhepID = table.Column<int>(type: "INTEGER", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", nullable: false),
                    PlaceOfOrigin = table.Column<string>(type: "TEXT", nullable: false),
                    Rank = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    Department = table.Column<string>(type: "TEXT", nullable: false),
                    PlaceToLeave = table.Column<string>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: false),
                    DateStartLeaving = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NumberOfDaysLeave = table.Column<int>(type: "INTEGER", nullable: false),
                    DaysRemain = table.Column<int>(type: "INTEGER", nullable: false),
                    IsApplyToYearLeave = table.Column<bool>(type: "INTEGER", nullable: false),
                    State = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietNghiPhep", x => new { x.UserId, x.NghiPhepID });
                    table.ForeignKey(
                        name: "FK_NghiPhepID_Id_NghiPhep",
                        column: x => x.NghiPhepID,
                        principalTable: "NghiPhep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserId_Id_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNghiPhep_NghiPhepID",
                table: "ChiTietNghiPhep",
                column: "NghiPhepID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietNghiPhep");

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
    }
}
