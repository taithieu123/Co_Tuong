using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class FixPhienDangNhapFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_phien_dang_nhap_nguoi_dung_nguoi_dung_id1",
                table: "phien_dang_nhap");

            migrationBuilder.DropIndex(
                name: "ix_phien_dang_nhap_nguoi_dung_id1",
                table: "phien_dang_nhap");

            migrationBuilder.DropColumn(
                name: "nguoi_dung_id1",
                table: "phien_dang_nhap");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "nguoi_dung_id1",
                table: "phien_dang_nhap",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_phien_dang_nhap_nguoi_dung_id1",
                table: "phien_dang_nhap",
                column: "nguoi_dung_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_phien_dang_nhap_nguoi_dung_nguoi_dung_id1",
                table: "phien_dang_nhap",
                column: "nguoi_dung_id1",
                principalTable: "nguoi_dung",
                principalColumn: "id");
        }
    }
}
