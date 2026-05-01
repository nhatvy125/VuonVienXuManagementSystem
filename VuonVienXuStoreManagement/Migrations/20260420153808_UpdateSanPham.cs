using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuonVienXuStoreManagement.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSanPham : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoaiSP",
                table: "SanPhams",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaiSP",
                table: "SanPhams");
        }
    }
}
