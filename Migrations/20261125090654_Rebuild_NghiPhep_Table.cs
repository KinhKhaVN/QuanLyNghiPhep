using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class Rebuild_NghiPhep_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaiPhep",
                table: "NghiPhep");

            migrationBuilder.RenameColumn(
                name: "SoNgayNghi",
                table: "NghiPhep",
                newName: "UsersJoin");

            migrationBuilder.RenameColumn(
                name: "NoiNghi",
                table: "NghiPhep",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "NgayBatDauNghi",
                table: "NghiPhep",
                newName: "DateCreated");

            migrationBuilder.AddColumn<int>(
                name: "State",
                table: "NghiPhep",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "State",
                table: "NghiPhep");

            migrationBuilder.RenameColumn(
                name: "UsersJoin",
                table: "NghiPhep",
                newName: "SoNgayNghi");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "NghiPhep",
                newName: "NoiNghi");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                table: "NghiPhep",
                newName: "NgayBatDauNghi");

            migrationBuilder.AddColumn<string>(
                name: "LoaiPhep",
                table: "NghiPhep",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
