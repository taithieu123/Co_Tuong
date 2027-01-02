using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueRatingHistoryPerMatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
            name: "ux_lich_su_diem_tran_nguoi_dung",
            table: "lich_su_diem",
            columns: new[] { "tran_co_id", "nguoi_dung_id" },
            unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
            name: "ux_lich_su_diem_tran_nguoi_dung",
            table: "lich_su_diem");
        }
    }
}
