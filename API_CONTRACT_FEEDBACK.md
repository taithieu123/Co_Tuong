# Ghi chú chênh lệch API_CONTRACT.md so với Backend/DB hiện tại

File này ghi lại các điểm FE cần chỉnh trong `API_CONTRACT.md` để khớp với backend ASP.NET Core + DB (spec BA/DA) đang triển khai. BE vẫn giữ nguyên DB theo spec BA.

## 1. Nghiêm trọng — realtime

- Contract dùng **Socket.IO** (`socket.io-client`, events `phong:vao`, `tran:di_nuoc`…).
- BE dùng **SignalR** (ASP.NET Core). Hai protocol không tương thích.
- → FE phải đổi sang `@microsoft/signalr` hoặc BE phải viết layer Socket.IO. Cần team chốt 1 hướng.

## 2. Enum `trang_thai` người dùng

| Contract | BE/DB thực tế |
|---|---|
| `HOAT_DONG` | `ACTIVE` |
| `CHUA_KICH_HOAT` | `CHUA_KICH_HOAT` (BE đã thêm) |
| `BI_KHOA` | `LOCKED` / `BANNED` (DB có cả 2) |

## 3. Enum các bảng khác (contract → BE)

| Trường | Contract | BE/DB |
|---|---|---|
| `QUAN_HE.trang_thai` | `DA_KET_BAN`, `DA_TU_CHOI` | `DA_BAN`, `DA_HUY` |
| `PHONG.loai_phong` | `CONG_KHAI`, `RIENG_TU` | `PUBLIC`, `PRIVATE`, `PVE_AI` |
| `PHONG.trang_thai` | `DANG_CHO`, `DANG_DAU`, `DA_DONG`, `HET_HAN` | `WAITING`, `PLAYING`, `FINISHED`, `CLOSED` |
| `THANH_VIEN.ben_co_mong_muon` | `DO`, `DEN`, `NGAU_NHIEN` | `RED`, `BLACK`, `RANDOM` |
| `THANH_VIEN.trang_thai` | `BI_MOI_RA` | `BI_DAI` |
| `LOI_MOI.trang_thai` | `DA_CHAP_NHAN`, `DA_TU_CHOI` | `CHAP_NHAN`, `TU_CHOI` |
| `CUOC_GOI.trang_thai` | `DANG_GOI`, `DANG_DIEN_RA`, `DA_KET_THUC`, `DA_TU_CHOI`, `NHO_MAY` | `DANG_DO_CHUONG`, `DA_CHAP_NHAN`, `DANG_GOI`, `KET_THUC`, `BI_TU_CHOI`, `NHO_L_GOI` |
| `TRAN.che_do` | `TRUC_TUYEN`, `VOI_MAY`, `TU_BAN_CO_LUU` | `PVP_ONLINE`, `PVE_AI`, `LUYEN_TAP` |
| `TRAN.trang_thai` | `DANG_DIEN_RA`, `DA_KET_THUC`, `DA_HUY` | `CHO_BAT_DAU`, `DANG_DIEN_RA`, `DO_THANG`, `DEN_THANG`, `HOA`, `HUY` |
| `ben_co` / `ben_thang` | `DO`, `DEN`, `HOA` | `RED`, `BLACK`, `NONE` |
| `LICH_SU_DIEM.ly_do` | `THANG_TRAN_XEP_HANG`… | `THANG`, `THUA`, `HOA`, `THUONG`, `PHAT`, `DIEU_CHINH` |
| `NGUOI_CHOI.ket_qua` | `THANG`, `HOA`, `THUA`, null | `THANG`, `THUA`, `HOA`, `HUY` |
| `TIN_NHAN.kenh_chat` | `PHONG`, `TRAN`, `RIENG` | `GLOBAL`, `PHONG_CHOI`, `TRAN_DAU`, `CA_NHAN` (contract thiếu `GLOBAL`) |
| `TIN_NHAN.loai_tin_nhan` | `VAN_BAN`, `HE_THONG`, `BIEN_BAN` | `TEXT`, `EMOJI`, `SYSTEM` |

## 4. Tên trường

- `BanCoDaLuu`: contract dùng `tran_co_id` → DB/BE dùng **`tran_co_goc_id`** (cả JSON response lẫn body POST `/ban-co-da-luu`).

## 5. Endpoint contract thiếu so với yêu cầu ticket

BE sẽ implement thêm (FE cập nhật contract):

- `POST /api/auth/resend-otp` — gửi lại OTP (cooldown 60s)
- `POST /api/auth/reset-password` — đặt lại mật khẩu sau quên MK
- `POST /api/auth/logout-all` — đăng xuất mọi thiết bị

## 6. Khác biệt hạ tầng

- Base URL BE: `http://<host>:5122/api` (contract ghi `:4000` của bản Node mẫu)
- JSON: BE trả **snake_case** + enum dạng string; `id` (bigint) trả `number`
- Lỗi format BE theo contract: `{ "ma_loi": "...", "thong_bao": "..." }`
