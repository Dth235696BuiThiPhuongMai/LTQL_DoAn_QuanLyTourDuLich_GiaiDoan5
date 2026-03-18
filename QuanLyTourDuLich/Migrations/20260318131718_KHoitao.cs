using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTourDuLich.Migrations
{
    /// <inheritdoc />
    public partial class KHoitao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "TongTien",
                table: "DatVe",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "DonGia",
                table: "DatVe",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonGia",
                table: "DatVe");

            migrationBuilder.AlterColumn<int>(
                name: "TongTien",
                table: "DatVe",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
