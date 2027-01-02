using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class AddMaXacThuc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "nguoi_dung_id1",
                table: "phien_dang_nhap",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ma_xac_thuc",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nguoi_dung_id = table.Column<long>(type: "bigint", nullable: true),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ma_xac_thuc_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    loai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    het_han_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    so_lan_sai = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    lan_gui_cuoi_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    da_su_dung_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ma_xac_thuc", x => x.id);
                    table.ForeignKey(
                        name: "fk_ma_xac_thuc_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_phien_dang_nhap_nguoi_dung_id1",
                table: "phien_dang_nhap",
                column: "nguoi_dung_id1");

            migrationBuilder.CreateIndex(
                name: "ix_ma_xac_thuc_email_loai",
                table: "ma_xac_thuc",
                columns: new[] { "email", "loai" });

            migrationBuilder.CreateIndex(
                name: "ix_ma_xac_thuc_nguoi_dung_id",
                table: "ma_xac_thuc",
                column: "nguoi_dung_id");

            migrationBuilder.AddForeignKey(
                name: "fk_phien_dang_nhap_nguoi_dung_nguoi_dung_id1",
                table: "phien_dang_nhap",
                column: "nguoi_dung_id1",
                principalTable: "nguoi_dung",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_phien_dang_nhap_nguoi_dung_nguoi_dung_id1",
                table: "phien_dang_nhap");

            migrationBuilder.DropTable(
                name: "ma_xac_thuc");

            migrationBuilder.DropIndex(
                name: "ix_phien_dang_nhap_nguoi_dung_id1",
                table: "phien_dang_nhap");

            migrationBuilder.DropColumn(
                name: "nguoi_dung_id1",
                table: "phien_dang_nhap");
        }
    }
}
