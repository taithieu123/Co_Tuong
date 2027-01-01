using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "nguoi_dung",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ten_dang_nhap = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mat_khau_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ten_hien_thi = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    anh_dai_dien_url = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    diem_xep_hang = table.Column<int>(type: "int", nullable: false, defaultValue: 1200),
                    tong_so_tran = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    so_tran_thang = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    so_tran_hoa = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    so_tran_thua = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    cap_nhat_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    dang_nhap_cuoi_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_nguoi_dung", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "phien_dang_nhap",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nguoi_dung_id = table.Column<long>(type: "bigint", nullable: false),
                    refresh_token_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    thiet_bi = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    het_han_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    thu_hoi_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_phien_dang_nhap", x => x.id);
                    table.ForeignKey(
                        name: "fk_phien_dang_nhap_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "phong_choi",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ma_phong = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ten_phong = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nguoi_tao_id = table.Column<long>(type: "bigint", nullable: false),
                    loai_phong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mat_khau_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    thoi_gian_moi_ben_giay = table.Column<int>(type: "int", nullable: false),
                    cong_them_moi_nuoc_giay = table.Column<short>(type: "smallint", nullable: false),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    het_han_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    dong_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_phong_choi", x => x.id);
                    table.ForeignKey(
                        name: "fk_phong_choi_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "quan_he_ban_be",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nguoi_dung_id_1 = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_dung_id_2 = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_gui_id = table.Column<long>(type: "bigint", nullable: false),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    phan_hoi_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    cap_nhat_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quan_he_ban_be", x => x.id);
                    table.CheckConstraint("ck_quan_he_id_order", "nguoi_dung_id_1 < nguoi_dung_id_2");
                    table.CheckConstraint("ck_quan_he_nguoi_gui", "nguoi_gui_id = nguoi_dung_id_1 OR nguoi_gui_id = nguoi_dung_id_2");
                    table.ForeignKey(
                        name: "fk_quan_he_ban_be_nguoi_dung_1",
                        column: x => x.nguoi_dung_id_1,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_quan_he_ban_be_nguoi_dung_2",
                        column: x => x.nguoi_dung_id_2,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_quan_he_ban_be_nguoi_dung_nguoi_gui_id",
                        column: x => x.nguoi_gui_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cuoc_goi_video",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    phong_choi_id = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_goi_id = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_nhan_id = table.Column<long>(type: "bigint", nullable: false),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    bat_dau_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ket_thuc_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cuoc_goi_video", x => x.id);
                    table.CheckConstraint("ck_cuoc_goi_khac_nhau", "nguoi_goi_id <> nguoi_nhan_id");
                    table.ForeignKey(
                        name: "fk_cuoc_goi_video_nguoi_dung_nguoi_goi_id",
                        column: x => x.nguoi_goi_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cuoc_goi_video_nguoi_dung_nguoi_nhan_id",
                        column: x => x.nguoi_nhan_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cuoc_goi_video_phong_choi_phong_choi_id",
                        column: x => x.phong_choi_id,
                        principalTable: "phong_choi",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "loi_moi_phong",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    phong_choi_id = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_gui_id = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_nhan_id = table.Column<long>(type: "bigint", nullable: false),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    gui_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    het_han_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    phan_hoi_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_loi_moi_phong", x => x.id);
                    table.ForeignKey(
                        name: "fk_loi_moi_phong_nguoi_dung_nguoi_gui_id",
                        column: x => x.nguoi_gui_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_loi_moi_phong_nguoi_dung_nguoi_nhan_id",
                        column: x => x.nguoi_nhan_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_loi_moi_phong_phong_choi_phong_choi_id",
                        column: x => x.phong_choi_id,
                        principalTable: "phong_choi",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "thanh_vien_phong",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    phong_choi_id = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_dung_id = table.Column<long>(type: "bigint", nullable: false),
                    vai_tro = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ben_co_mong_muon = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    san_sang = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    vao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    roi_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_thanh_vien_phong", x => x.id);
                    table.ForeignKey(
                        name: "fk_thanh_vien_phong_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_thanh_vien_phong_phong_choi_phong_choi_id",
                        column: x => x.phong_choi_id,
                        principalTable: "phong_choi",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ban_co_da_luu",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nguoi_dung_id = table.Column<long>(type: "bigint", nullable: false),
                    tran_co_goc_id = table.Column<long>(type: "bigint", nullable: true),
                    phong_choi_id = table.Column<long>(type: "bigint", nullable: true),
                    tieu_de = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mo_ta = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ma_fen = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ben_dang_di = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    thoi_gian_do_con_lai_ms = table.Column<long>(type: "bigint", nullable: true),
                    thoi_gian_den_con_lai_ms = table.Column<long>(type: "bigint", nullable: true),
                    la_cong_khai = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    cap_nhat_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    xoa_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ban_co_da_luu", x => x.id);
                    table.ForeignKey(
                        name: "fk_ban_co_da_luu_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ban_co_da_luu_phong_choi_phong_choi_id",
                        column: x => x.phong_choi_id,
                        principalTable: "phong_choi",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tran_co",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    phong_choi_id = table.Column<long>(type: "bigint", nullable: true),
                    ban_co_da_luu_id = table.Column<long>(type: "bigint", nullable: true),
                    so_van = table.Column<short>(type: "smallint", nullable: false),
                    che_do = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    trang_thai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    co_tinh_diem_xep_hang = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    ben_dang_di = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ben_thang = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ly_do_ket_thuc = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    thoi_gian_ban_dau_moi_ben_giay = table.Column<int>(type: "int", nullable: false),
                    cong_them_moi_nuoc_giay = table.Column<short>(type: "smallint", nullable: false),
                    thoi_gian_do_con_lai_ms = table.Column<long>(type: "bigint", nullable: false),
                    thoi_gian_den_con_lai_ms = table.Column<long>(type: "bigint", nullable: false),
                    luot_bat_dau_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ma_fen_hien_tai = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    so_nuoc_di = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    phien_ban = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    bat_dau_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ket_thuc_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    cap_nhat_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tran_co", x => x.id);
                    table.ForeignKey(
                        name: "fk_tran_co_ban_co_da_luu_ban_co_da_luu_id",
                        column: x => x.ban_co_da_luu_id,
                        principalTable: "ban_co_da_luu",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_tran_co_phong_choi_phong_choi_id",
                        column: x => x.phong_choi_id,
                        principalTable: "phong_choi",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "lich_su_diem",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nguoi_dung_id = table.Column<long>(type: "bigint", nullable: false),
                    tran_co_id = table.Column<long>(type: "bigint", nullable: true),
                    diem_truoc = table.Column<int>(type: "int", nullable: false),
                    thay_doi_diem = table.Column<int>(type: "int", nullable: false),
                    diem_sau = table.Column<int>(type: "int", nullable: false),
                    ly_do = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lich_su_diem", x => x.id);
                    table.CheckConstraint("ck_lich_su_diem_cong", "diem_sau = diem_truoc + thay_doi_diem");
                    table.ForeignKey(
                        name: "fk_lich_su_diem_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_lich_su_diem_tran_co_tran_co_id",
                        column: x => x.tran_co_id,
                        principalTable: "tran_co",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "nguoi_choi_tran",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tran_co_id = table.Column<long>(type: "bigint", nullable: false),
                    loai_nguoi_choi = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nguoi_dung_id = table.Column<long>(type: "bigint", nullable: true),
                    ben_co = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    do_kho_may = table.Column<sbyte>(type: "tinyint", nullable: true),
                    ket_qua = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_nguoi_choi_tran", x => x.id);
                    table.CheckConstraint("ck_nguoi_choi_may", "(loai_nguoi_choi = 'NGUOI' AND nguoi_dung_id IS NOT NULL AND do_kho_may IS NULL) OR (loai_nguoi_choi = 'MAY' AND nguoi_dung_id IS NULL AND do_kho_may IS NOT NULL)");
                    table.ForeignKey(
                        name: "fk_nguoi_choi_tran_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_nguoi_choi_tran_tran_co_tran_co_id",
                        column: x => x.tran_co_id,
                        principalTable: "tran_co",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tin_nhan",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    kenh_chat = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    phong_choi_id = table.Column<long>(type: "bigint", nullable: true),
                    tran_co_id = table.Column<long>(type: "bigint", nullable: true),
                    nguoi_nhan_id = table.Column<long>(type: "bigint", nullable: true),
                    nguoi_gui_id = table.Column<long>(type: "bigint", nullable: false),
                    loai_tin_nhan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    noi_dung = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    gui_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    xoa_luc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tin_nhan", x => x.id);
                    table.CheckConstraint("ck_tin_nhan_kenh", "\r\n                    (kenh_chat = 'GLOBAL' AND phong_choi_id IS NULL AND tran_co_id IS NULL AND nguoi_nhan_id IS NULL)\r\n                    OR (kenh_chat = 'PHONG_CHOI' AND phong_choi_id IS NOT NULL)\r\n                    OR (kenh_chat = 'TRAN_DAU' AND tran_co_id IS NOT NULL)\r\n                    OR (kenh_chat = 'CA_NHAN' AND nguoi_nhan_id IS NOT NULL)");
                    table.ForeignKey(
                        name: "fk_tin_nhan_nguoi_dung_nguoi_gui_id",
                        column: x => x.nguoi_gui_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_tin_nhan_nguoi_dung_nguoi_nhan_id",
                        column: x => x.nguoi_nhan_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_tin_nhan_phong_choi_phong_choi_id",
                        column: x => x.phong_choi_id,
                        principalTable: "phong_choi",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_tin_nhan_tran_co_tran_co_id",
                        column: x => x.tran_co_id,
                        principalTable: "tran_co",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "nuoc_di",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tran_co_id = table.Column<long>(type: "bigint", nullable: false),
                    nguoi_choi_tran_id = table.Column<long>(type: "bigint", nullable: false),
                    so_thu_tu = table.Column<int>(type: "int", nullable: false),
                    ma_quan_co = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hang_xuat_phat = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    cot_xuat_phat = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    hang_dich = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    cot_dich = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    ma_quan_bi_an = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    thoi_gian_suy_nghi_ms = table.Column<long>(type: "bigint", nullable: false),
                    thoi_gian_con_lai_ms = table.Column<long>(type: "bigint", nullable: false),
                    tao_luc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_nuoc_di", x => x.id);
                    table.ForeignKey(
                        name: "fk_nuoc_di_nguoi_choi_tran_nguoi_choi_tran_id",
                        column: x => x.nguoi_choi_tran_id,
                        principalTable: "nguoi_choi_tran",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_nuoc_di_tran_co_tran_co_id",
                        column: x => x.tran_co_id,
                        principalTable: "tran_co",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_ban_co_da_luu_nguoi_dung_id_tao_luc",
                table: "ban_co_da_luu",
                columns: new[] { "nguoi_dung_id", "tao_luc" });

            migrationBuilder.CreateIndex(
                name: "ix_ban_co_da_luu_phong_choi_id",
                table: "ban_co_da_luu",
                column: "phong_choi_id");

            migrationBuilder.CreateIndex(
                name: "ix_ban_co_da_luu_tran_co_goc_id",
                table: "ban_co_da_luu",
                column: "tran_co_goc_id");

            migrationBuilder.CreateIndex(
                name: "ix_cuoc_goi_video_nguoi_goi_id",
                table: "cuoc_goi_video",
                column: "nguoi_goi_id");

            migrationBuilder.CreateIndex(
                name: "ix_cuoc_goi_video_nguoi_nhan_id",
                table: "cuoc_goi_video",
                column: "nguoi_nhan_id");

            migrationBuilder.CreateIndex(
                name: "ix_cuoc_goi_video_phong_choi_id",
                table: "cuoc_goi_video",
                column: "phong_choi_id");

            migrationBuilder.CreateIndex(
                name: "ix_lich_su_diem_nguoi_dung_id",
                table: "lich_su_diem",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "ix_lich_su_diem_tran_co_id",
                table: "lich_su_diem",
                column: "tran_co_id");

            migrationBuilder.CreateIndex(
                name: "ix_loi_moi_phong_nguoi_gui_id",
                table: "loi_moi_phong",
                column: "nguoi_gui_id");

            migrationBuilder.CreateIndex(
                name: "ix_loi_moi_phong_nguoi_nhan_id",
                table: "loi_moi_phong",
                column: "nguoi_nhan_id");

            migrationBuilder.CreateIndex(
                name: "ix_loi_moi_phong_phong_choi_id",
                table: "loi_moi_phong",
                column: "phong_choi_id");

            migrationBuilder.CreateIndex(
                name: "ix_nguoi_choi_tran_nguoi_dung_id",
                table: "nguoi_choi_tran",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "ix_nguoi_choi_tran_tran_co_id_ben_co",
                table: "nguoi_choi_tran",
                columns: new[] { "tran_co_id", "ben_co" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_nguoi_dung_email",
                table: "nguoi_dung",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_nguoi_dung_ten_dang_nhap",
                table: "nguoi_dung",
                column: "ten_dang_nhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_nuoc_di_nguoi_choi_tran_id",
                table: "nuoc_di",
                column: "nguoi_choi_tran_id");

            migrationBuilder.CreateIndex(
                name: "ix_nuoc_di_tran_co_id_so_thu_tu",
                table: "nuoc_di",
                columns: new[] { "tran_co_id", "so_thu_tu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_phien_dang_nhap_nguoi_dung_id",
                table: "phien_dang_nhap",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "ix_phien_dang_nhap_refresh_token_hash",
                table: "phien_dang_nhap",
                column: "refresh_token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_phong_choi_ma_phong",
                table: "phong_choi",
                column: "ma_phong",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_phong_choi_nguoi_tao_id",
                table: "phong_choi",
                column: "nguoi_tao_id");

            migrationBuilder.CreateIndex(
                name: "ix_quan_he_ban_be_nguoi_dung_id_1_nguoi_dung_id_2",
                table: "quan_he_ban_be",
                columns: new[] { "nguoi_dung_id_1", "nguoi_dung_id_2" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_quan_he_ban_be_nguoi_dung_id2",
                table: "quan_he_ban_be",
                column: "nguoi_dung_id_2");

            migrationBuilder.CreateIndex(
                name: "ix_quan_he_ban_be_nguoi_gui_id",
                table: "quan_he_ban_be",
                column: "nguoi_gui_id");

            migrationBuilder.CreateIndex(
                name: "ix_thanh_vien_phong_nguoi_dung_id",
                table: "thanh_vien_phong",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "ix_thanh_vien_phong_phong_choi_id_nguoi_dung_id",
                table: "thanh_vien_phong",
                columns: new[] { "phong_choi_id", "nguoi_dung_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tin_nhan_kenh_chat_gui_luc",
                table: "tin_nhan",
                columns: new[] { "kenh_chat", "gui_luc" });

            migrationBuilder.CreateIndex(
                name: "ix_tin_nhan_nguoi_gui_id",
                table: "tin_nhan",
                column: "nguoi_gui_id");

            migrationBuilder.CreateIndex(
                name: "ix_tin_nhan_nguoi_nhan_id_gui_luc",
                table: "tin_nhan",
                columns: new[] { "nguoi_nhan_id", "gui_luc" });

            migrationBuilder.CreateIndex(
                name: "ix_tin_nhan_phong_choi_id_gui_luc",
                table: "tin_nhan",
                columns: new[] { "phong_choi_id", "gui_luc" });

            migrationBuilder.CreateIndex(
                name: "ix_tin_nhan_tran_co_id_gui_luc",
                table: "tin_nhan",
                columns: new[] { "tran_co_id", "gui_luc" });

            migrationBuilder.CreateIndex(
                name: "ix_tran_co_ban_co_da_luu_id",
                table: "tran_co",
                column: "ban_co_da_luu_id");

            migrationBuilder.CreateIndex(
                name: "ix_tran_co_phong_choi_id_so_van",
                table: "tran_co",
                columns: new[] { "phong_choi_id", "so_van" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_ban_co_da_luu_tran_co_tran_co_goc_id",
                table: "ban_co_da_luu",
                column: "tran_co_goc_id",
                principalTable: "tran_co",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_ban_co_da_luu_nguoi_dung_nguoi_dung_id",
                table: "ban_co_da_luu");

            migrationBuilder.DropForeignKey(
                name: "fk_phong_choi_nguoi_dung_nguoi_tao_id",
                table: "phong_choi");

            migrationBuilder.DropForeignKey(
                name: "fk_ban_co_da_luu_phong_choi_phong_choi_id",
                table: "ban_co_da_luu");

            migrationBuilder.DropForeignKey(
                name: "fk_tran_co_phong_choi_phong_choi_id",
                table: "tran_co");

            migrationBuilder.DropForeignKey(
                name: "fk_ban_co_da_luu_tran_co_tran_co_goc_id",
                table: "ban_co_da_luu");

            migrationBuilder.DropTable(
                name: "cuoc_goi_video");

            migrationBuilder.DropTable(
                name: "lich_su_diem");

            migrationBuilder.DropTable(
                name: "loi_moi_phong");

            migrationBuilder.DropTable(
                name: "nuoc_di");

            migrationBuilder.DropTable(
                name: "phien_dang_nhap");

            migrationBuilder.DropTable(
                name: "quan_he_ban_be");

            migrationBuilder.DropTable(
                name: "thanh_vien_phong");

            migrationBuilder.DropTable(
                name: "tin_nhan");

            migrationBuilder.DropTable(
                name: "nguoi_choi_tran");

            migrationBuilder.DropTable(
                name: "nguoi_dung");

            migrationBuilder.DropTable(
                name: "phong_choi");

            migrationBuilder.DropTable(
                name: "tran_co");

            migrationBuilder.DropTable(
                name: "ban_co_da_luu");
        }
    }
}
