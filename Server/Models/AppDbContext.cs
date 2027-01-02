using Microsoft.EntityFrameworkCore;

namespace Server.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<NguoiDung> NguoiDung => Set<NguoiDung>();
    public DbSet<PhienDangNhap> PhienDangNhap => Set<PhienDangNhap>();
    public DbSet<QuanHeBanBe> QuanHeBanBe => Set<QuanHeBanBe>();
    public DbSet<PhongChoi> PhongChoi => Set<PhongChoi>();
    public DbSet<ThanhVienPhong> ThanhVienPhong => Set<ThanhVienPhong>();
    public DbSet<LoiMoiPhong> LoiMoiPhong => Set<LoiMoiPhong>();
    public DbSet<BanCoDaLuu> BanCoDaLuu => Set<BanCoDaLuu>();
    public DbSet<TranCo> TranCo => Set<TranCo>();
    public DbSet<NguoiChoiTran> NguoiChoiTran => Set<NguoiChoiTran>();
    public DbSet<NuocDi> NuocDi => Set<NuocDi>();
    public DbSet<LichSuDiem> LichSuDiem => Set<LichSuDiem>();
    public DbSet<TinNhan> TinNhan => Set<TinNhan>();
    public DbSet<CuocGoiVideo> CuocGoiVideo => Set<CuocGoiVideo>();
    public DbSet<MaXacThuc> MaXacThuc => Set<MaXacThuc>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- NGUOI_DUNG ----------
        modelBuilder.Entity<NguoiDung>(e =>
        {
            e.ToTable("nguoi_dung");
            e.Property(x => x.TenDangNhap).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.TenDangNhap).IsUnique();
            e.Property(x => x.Email).HasMaxLength(100);
            e.HasIndex(x => x.Email).IsUnique(); // MySQL: nhieu NULL van hop le trong UNIQUE
            e.Property(x => x.MatKhauHash).HasMaxLength(255).IsRequired();
            e.Property(x => x.TenHienThi).HasMaxLength(100).IsRequired();
            e.Property(x => x.AnhDaiDienUrl).HasMaxLength(500);
            e.Property(x => x.DiemXepHang).HasDefaultValue(1200);
            e.Property(x => x.TongSoTran).HasDefaultValue(0);
            e.Property(x => x.SoTranThang).HasDefaultValue(0);
            e.Property(x => x.SoTranHoa).HasDefaultValue(0);
            e.Property(x => x.SoTranThua).HasDefaultValue(0);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- PHIEN_DANG_NHAP ----------
        modelBuilder.Entity<PhienDangNhap>(e =>
        {
            e.ToTable("phien_dang_nhap");
            e.HasOne(p => p.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
            e.Property(x => x.RefreshTokenHash).HasMaxLength(255).IsRequired();
            e.HasIndex(x => x.RefreshTokenHash).IsUnique();
            e.Property(x => x.ThietBi).HasMaxLength(255);
        });

        // ---------- QUAN_HE_BAN_BE ----------
        modelBuilder.Entity<QuanHeBanBe>(e =>
        {
            e.ToTable("quan_he_ban_be", t =>
            {
                t.HasCheckConstraint("ck_quan_he_id_order", "nguoi_dung_id_1 < nguoi_dung_id_2");
                t.HasCheckConstraint("ck_quan_he_nguoi_gui", "nguoi_gui_id = nguoi_dung_id_1 OR nguoi_gui_id = nguoi_dung_id_2");
            });
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId1)
                .HasConstraintName("fk_quan_he_ban_be_nguoi_dung_1");
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId2)
                .HasConstraintName("fk_quan_he_ban_be_nguoi_dung_2");
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiGuiId);
            e.Property(x => x.NguoiDungId1).HasColumnName("nguoi_dung_id_1");
            e.Property(x => x.NguoiDungId2).HasColumnName("nguoi_dung_id_2");
            e.HasIndex(x => new { x.NguoiDungId1, x.NguoiDungId2 }).IsUnique();
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- PHONG_CHOI ----------
        modelBuilder.Entity<PhongChoi>(e =>
        {
            e.ToTable("phong_choi");
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
            e.Property(x => x.MaPhong).HasMaxLength(12).IsRequired();
            e.HasIndex(x => x.MaPhong).IsUnique();
            e.Property(x => x.TenPhong).HasMaxLength(100);
            e.Property(x => x.LoaiPhong).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.MatKhauHash).HasMaxLength(255);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- THANH_VIEN_PHONG ----------
        modelBuilder.Entity<ThanhVienPhong>(e =>
        {
            e.ToTable("thanh_vien_phong");
            e.HasOne<PhongChoi>().WithMany().HasForeignKey(x => x.PhongChoiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasIndex(x => new { x.PhongChoiId, x.NguoiDungId }).IsUnique();
            e.Property(x => x.VaiTro).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.BenCoMongMuon).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.SanSang).HasDefaultValue(false);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- LOI_MOI_PHONG ----------
        modelBuilder.Entity<LoiMoiPhong>(e =>
        {
            e.ToTable("loi_moi_phong");
            e.HasOne<PhongChoi>().WithMany().HasForeignKey(x => x.PhongChoiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiGuiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiNhanId);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- BAN_CO_DA_LUU ----------
        modelBuilder.Entity<BanCoDaLuu>(e =>
        {
            e.ToTable("ban_co_da_luu");
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne<TranCo>().WithMany().HasForeignKey(x => x.TranCoGocId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne<PhongChoi>().WithMany().HasForeignKey(x => x.PhongChoiId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.TieuDe).HasMaxLength(100).IsRequired();
            e.Property(x => x.MoTa).HasMaxLength(500);
            e.Property(x => x.MaFen).HasMaxLength(255).IsRequired();
            e.Property(x => x.BenDangDi).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.LaCongKhai).HasDefaultValue(false);
            e.HasIndex(x => new { x.NguoiDungId, x.TaoLuc });
        });

        // ---------- TRAN_CO ----------
        modelBuilder.Entity<TranCo>(e =>
        {
            e.ToTable("tran_co");
            e.HasOne<PhongChoi>().WithMany().HasForeignKey(x => x.PhongChoiId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne<BanCoDaLuu>().WithMany().HasForeignKey(x => x.BanCoDaLuuId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.PhongChoiId, x.SoVan }).IsUnique(); // MySQL: nhieu NULL trong PK-composite van cho phep
            e.Property(x => x.CheDo).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.CoTinhDiemXepHang).HasDefaultValue(true);
            e.Property(x => x.BenDangDi).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.BenThang).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.LyDoKetThuc).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.MaFenHienTai).HasMaxLength(255).IsRequired();
            e.Property(x => x.SoNuocDi).HasDefaultValue(0);
            e.Property(x => x.PhienBan).HasDefaultValue(1);
        });

        // ---------- NGUOI_CHOI_TRAN ----------
        modelBuilder.Entity<NguoiChoiTran>(e =>
        {
            e.ToTable("nguoi_choi_tran", t =>
            {
                t.HasCheckConstraint("ck_nguoi_choi_may",
                    "(loai_nguoi_choi = 'NGUOI' AND nguoi_dung_id IS NOT NULL AND do_kho_may IS NULL) " +
                    "OR (loai_nguoi_choi = 'MAY' AND nguoi_dung_id IS NULL AND do_kho_may IS NOT NULL)");
            });
            e.HasOne<TranCo>().WithMany().HasForeignKey(x => x.TranCoId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasIndex(x => new { x.TranCoId, x.BenCo }).IsUnique();
            e.Property(x => x.LoaiNguoiChoi).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.BenCo).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.DoKhoMay).HasColumnType("tinyint");
            e.Property(x => x.KetQua).HasConversion<string>().HasMaxLength(10);
        });

        // ---------- NUOC_DI ----------
        modelBuilder.Entity<NuocDi>(e =>
        {
            e.ToTable("nuoc_di");
            e.HasOne<TranCo>().WithMany().HasForeignKey(x => x.TranCoId);
            e.HasOne<NguoiChoiTran>().WithMany().HasForeignKey(x => x.NguoiChoiTranId);
            e.HasIndex(x => new { x.TranCoId, x.SoThuTu }).IsUnique();
            e.Property(x => x.MaQuanCo).HasMaxLength(5).IsRequired();
            e.Property(x => x.MaQuanBiAn).HasMaxLength(5);
        });

        // ---------- LICH_SU_DIEM ----------
        modelBuilder.Entity<LichSuDiem>(e =>
        {
            e.ToTable("lich_su_diem", t =>
            {
                t.HasCheckConstraint("ck_lich_su_diem_cong", "diem_sau = diem_truoc + thay_doi_diem");
            });
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne<TranCo>().WithMany().HasForeignKey(x => x.TranCoId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.LyDo).HasConversion<string>().HasMaxLength(30);

            e.HasIndex(x => new { x.TranCoId, x.NguoiDungId })
            .IsUnique()
            .HasDatabaseName("ux_lich_su_diem_tran_nguoi_dung");
        });

        // ---------- TIN_NHAN ----------
        modelBuilder.Entity<TinNhan>(e =>
        {
            e.ToTable("tin_nhan", t =>
            {
                t.HasCheckConstraint("ck_tin_nhan_kenh", @"
                    (kenh_chat = 'GLOBAL' AND phong_choi_id IS NULL AND tran_co_id IS NULL AND nguoi_nhan_id IS NULL)
                    OR (kenh_chat = 'PHONG_CHOI' AND phong_choi_id IS NOT NULL)
                    OR (kenh_chat = 'TRAN_DAU' AND tran_co_id IS NOT NULL)
                    OR (kenh_chat = 'CA_NHAN' AND nguoi_nhan_id IS NOT NULL)");
            });
            e.HasOne<PhongChoi>().WithMany().HasForeignKey(x => x.PhongChoiId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasOne<TranCo>().WithMany().HasForeignKey(x => x.TranCoId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiNhanId).OnDelete(DeleteBehavior.ClientSetNull);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiGuiId);
            e.HasIndex(x => new { x.PhongChoiId, x.GuiLuc });
            e.HasIndex(x => new { x.TranCoId, x.GuiLuc });
            e.HasIndex(x => new { x.NguoiNhanId, x.GuiLuc });
            e.HasIndex(x => new { x.KenhChat, x.GuiLuc }); // ho tro load kenh GLOBAL gan nhat
            e.Property(x => x.KenhChat).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.LoaiTinNhan).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.NoiDung).HasColumnType("text").IsRequired();
        });

        // ---------- CUOC_GOI_VIDEO ----------
        modelBuilder.Entity<CuocGoiVideo>(e =>
        {
            e.ToTable("cuoc_goi_video", t =>
            {
                t.HasCheckConstraint("ck_cuoc_goi_khac_nhau", "nguoi_goi_id <> nguoi_nhan_id");
            });
            e.HasOne<PhongChoi>().WithMany().HasForeignKey(x => x.PhongChoiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiGoiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiNhanId);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- MA_XAC_THUC ----------
        modelBuilder.Entity<MaXacThuc>(e =>
        {
            e.ToTable("ma_xac_thuc");
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            e.Property(x => x.Email).HasMaxLength(100).IsRequired();
            e.Property(x => x.MaXacThucHash).HasMaxLength(255).IsRequired();
            e.Property(x => x.Loai).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.SoLanSai).HasDefaultValue(0);
            e.HasIndex(x => new { x.Email, x.Loai });
            e.HasIndex(x => x.NguoiDungId);
        });
    }
}
