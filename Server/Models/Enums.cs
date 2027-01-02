namespace Server.Models;

// Ten member trung voi gia tri luu trong DB (VARCHAR), khong doi ten khi migrate.
public enum TrangThaiNguoiDung { CHUA_KICH_HOAT, ACTIVE, LOCKED, BANNED }

public enum TrangThaiQuanHe { CHO_XAC_NHAN, DA_BAN, DA_CHAN, DA_HUY }

public enum LoaiPhong { PUBLIC, PRIVATE, PVE_AI }

public enum TrangThaiPhong { WAITING, PLAYING, FINISHED, CLOSED }

public enum VaiTroThanhVien { CHU_PHONG, NGUOI_CHOI, KHAN_GIA }

public enum TrangThaiThanhVien { TRONG_PHONG, DA_ROI, BI_DAI }

public enum BenCo { RED, BLACK }

public enum TrangThaiMoiPhong { CHO_PHAN_HOI, CHAP_NHAN, TU_CHOI, HET_HAN }

public enum CheDoTran { PVP_ONLINE, PVE_AI, LUYEN_TAP }

public enum TrangThaiTran { CHO_BAT_DAU, DANG_DIEN_RA, DO_THANG, DEN_THANG, HOA, HUY }

public enum LyDoKetThuc { CHIEU_BI, HET_GIO, DAU_HANG, THOA_THUAN_HOA, MAT_KET_NOI, KHAC }

public enum LoaiNguoiChoi { NGUOI, MAY }

public enum DoKhoMay : byte { De = 1, TrungBinh = 2, Kho = 3 }

public enum KetQuaTran { THANG, THUA, HOA, HUY }

public enum LyDoDiem { THANG, THUA, HOA, THUONG, PHAT, DIEU_CHINH }

public enum LoaiTinNhan { TEXT, EMOJI, SYSTEM }

public enum KenhChat { GLOBAL, PHONG_CHOI, TRAN_DAU, CA_NHAN }

public enum TrangThaiCuocGoi { DANG_DO_CHUONG, DA_CHAP_NHAN, DANG_GOI, KET_THUC, BI_TU_CHOI, NHO_L_GOI }

public enum LoaiMaXacThuc { DANG_KY, KHOI_PHUC }
