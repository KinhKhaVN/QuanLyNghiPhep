using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace app.Migrations
{
    /// <inheritdoc />
    public partial class Add_NoiNghiColumn_Rename_Columns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ThoiGianNghi",
                table: "NghiPhep",
                newName: "NoiNghi");

            migrationBuilder.RenameColumn(
                name: "LoaiNghiPhep",
                table: "NghiPhep",
                newName: "NgayBatDauNghi");

            migrationBuilder.AddColumn<string>(
                name: "LoaiPhep",
                table: "NghiPhep",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaiPhep",
                table: "NghiPhep");

            migrationBuilder.RenameColumn(
                name: "NoiNghi",
                table: "NghiPhep",
                newName: "ThoiGianNghi");

            migrationBuilder.RenameColumn(
                name: "NgayBatDauNghi",
                table: "NghiPhep",
                newName: "LoaiNghiPhep");
        }
    }
}
