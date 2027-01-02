# API Contract — Kỳ Đài (Theo mô hình ERD 13 bảng)

Tài liệu thống nhất giao tiếp giữa **Frontend** (React + TypeScript + Vite) và **Backend** (Node.js/Express + Socket.IO + SQL), bám sát **đầy đủ 13 bảng trong ERD** đã thiết kế.

---

## 1. Quy ước chung

- **Base URL (dev):** `http://localhost:4000/api`
- **WebSocket (Socket.IO):** `http://localhost:4000` (gửi `{ auth: { accessToken } }` khi kết nối)
- **Định dạng dữ liệu:** JSON (`Content-Type: application/json`)
- **Đặt tên trường JSON:** Dùng **`snake_case` tiếng Việt không dấu giống hệt ERD** để FE ↔ BE ↔ DB đồng nhất, không bị lệch tên trường.
- **Thời gian:** Chuẩn ISO-8601 UTC (`"2027-01-01T09:00:00Z"`). Các trường có hậu tố `_ms` là mili-giây (`BIGINT`), `_giay` là giây (`INT`).
- **Xác thực:** Các endpoint có gắn `[Auth]` yêu cầu header:
  ```http
  Authorization: Bearer <access_token>
  ```
  `access_token` có thời hạn ngắn (vd: 15 phút). Khi hết hạn, FE gọi `POST /auth/refresh` kèm `refresh_token` (được lưu hash trong bảng `PHIEN_DANG_NHAP`) để lấy token mới.
- **Quy tắc bảo mật bắt buộc:**
  - Tuyệt đối **không** trả `mat_khau_hash` (`NGUOI_DUNG`, `PHONG_CHOI`) và `refresh_token_hash` (`PHIEN_DANG_NHAP`) về FE.
  - Mật khẩu băm bằng `bcrypt` / `argon2`; refresh token băm bằng `SHA-256` trước khi lưu.
  - Mọi `id` kiểu `BIGINT` trả về JSON dạng `string` hoặc `number` (thống nhất `string` nếu lo vượt `Number.MAX_SAFE_INTEGER`).
- **Định dạng phản hồi chuẩn:**
  - Lỗi (`400 / 401 / 403 / 404 / 409 / 500`):
    ```json
    {
      "ma_loi": "SAI_MAT_KHAU",
      "thong_bao": "Mật khẩu phòng không chính xác."
    }
    ```
  - Lỗi `409 CONFLICT` riêng cho xung đột nước đi (`phien_ban` ở `TRAN_CO` đã thay đổi).

---

## 2. Giá trị Enum chuẩn dùng chung

| Trường | Các giá trị hợp lệ |
| --- | --- |
| `NGUOI_DUNG.trang_thai` | `HOAT_DONG`, `CHUA_KICH_HOAT`, `BI_KHOA` |
| `QUAN_HE_BAN_BE.trang_thai` | `CHO_XAC_NHAN`, `DA_KET_BAN`, `DA_TU_CHOI`, `DA_CHAN` |
| `PHONG_CHOI.loai_phong` | `CONG_KHAI`, `RIENG_TU` |
| `PHONG_CHOI.trang_thai` | `DANG_CHO`, `DANG_DAU`, `DA_DONG`, `HET_HAN` |
| `THANH_VIEN_PHONG.vai_tro` | `CHU_PHONG`, `NGUOI_CHOI`, `KHAN_GIA` |
| `THANH_VIEN_PHONG.ben_co_mong_muon` | `DO`, `DEN`, `NGAU_NHIEN` |
| `THANH_VIEN_PHONG.trang_thai` | `TRONG_PHONG`, `DA_ROI`, `BI_MOI_RA` |
| `LOI_MOI_PHONG.trang_thai` | `CHO_PHAN_HOI`, `DA_CHAP_NHAN`, `DA_TU_CHOI`, `HET_HAN` |
| `CUOC_GOI_VIDEO.trang_thai` | `DANG_GOI`, `DANG_DIEN_RA`, `DA_KET_THUC`, `DA_TU_CHOI`, `NHO_MAY` |
| `TRAN_CO.che_do` | `TRUC_TUYEN`, `VOI_MAY`, `TU_BAN_CO_LUU` |
| `TRAN_CO.trang_thai` | `DANG_DIEN_RA`, `DA_KET_THUC`, `DA_HUY` |
| `TRAN_CO.ben_dang_di` / `NGUOI_CHOI_TRAN.ben_co` | `DO`, `DEN` |
| `TRAN_CO.ben_thang` | `DO`, `DEN`, `HOA`, `null` |
| `TRAN_CO.ly_do_ket_thuc` | `CHIEU_BI`, `HET_GIO`, `DAU_HANG`, `THOA_THUAN_HOA`, `MAT_KET_NOI`, `null` |
| `NGUOI_CHOI_TRAN.loai_nguoi_choi` | `NGUOI`, `MAY` |
| `NGUOI_CHOI_TRAN.do_kho_may` | `1` (Dễ), `2` (Trung bình), `3` (Khó), `null` |
| `NGUOI_CHOI_TRAN.ket_qua` | `THANG`, `HOA`, `THUA`, `null` |
| `TIN_NHAN.kenh_chat` | `PHONG`, `TRAN`, `RIENG` |
| `TIN_NHAN.loai_tin_nhan` | `VAN_BAN`, `HE_THONG`, `BIEN_BAN` |

---

## 3. REST API theo từng nhóm bảng trong ERD

### 3.1. Xác thực & Phiên đăng nhập (`NGUOI_DUNG`, `PHIEN_DANG_NHAP`)

| Method | Endpoint | Auth | Request Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `POST` | `/auth/register` | Không | `{ ten_dang_nhap, email, mat_khau, ten_hien_thi }` | `{ thong_bao, nguoi_dung: NguoiDung }` *(tạo `trang_thai = CHUA_KICH_HOAT`, gửi OTP)* |
| `POST` | `/auth/verify-otp` | Không | `{ email, ma_otp, thiet_bi? }` | `{ access_token, refresh_token, nguoi_dung: NguoiDung }` *(tạo dòng `PHIEN_DANG_NHAP`)* |
| `POST` | `/auth/login` | Không | `{ dinh_danh, mat_khau, thiet_bi? }` *(email hoặc `ten_dang_nhap`)* | `{ access_token, refresh_token, nguoi_dung: NguoiDung }` *(cập nhật `dang_nhap_cuoi_luc`)* |
| `POST` | `/auth/refresh` | Không | `{ refresh_token }` | `{ access_token, refresh_token }` *(xoay vòng token cũ trong `PHIEN_DANG_NHAP`)* |
| `POST` | `/auth/logout` | `[Auth]` | `{ refresh_token }` | `{ ok: true }` *(cập nhật `thu_hoi_luc`)* |
| `POST` | `/auth/forgot-password` | Không | `{ email }` | `{ thong_bao }` |
| `GET` | `/auth/sessions` | `[Auth]` | — | `PhienDangNhap[]` *(không trả `refresh_token_hash`)* |
| `DELETE` | `/auth/sessions/:id` | `[Auth]` | — | `{ ok: true }` *(thu hồi phiên từ xa)* |

### 3.2. Hồ sơ kỳ thủ & Điểm Elo (`NGUOI_DUNG`, `LICH_SU_DIEM`)

| Method | Endpoint | Auth | Query / Body | Response (`200`) |
| --- | --- | --- | --- | --- |
| `GET` | `/nguoi-dung/toi` | `[Auth]` | — | `NguoiDung` |
| `PATCH` | `/nguoi-dung/toi` | `[Auth]` | `{ ten_hien_thi?, anh_dai_dien_url? }` | `NguoiDung` |
| `PATCH` | `/nguoi-dung/toi/mat-khau` | `[Auth]` | `{ mat_khau_cu, mat_khau_moi }` | `{ ok: true }` |
| `GET` | `/nguoi-dung/tim-kiem` | `[Auth]` | `?q=` | `NguoiDungRutGon[]` |
| `GET` | `/nguoi-dung/:id` | Không | — | `NguoiDungRutGon` |
| `GET` | `/nguoi-dung/toi/lich-su-diem` | `[Auth]` | `?limit=20&offset=0` | `LichSuDiem[]` |
| `GET` | `/bang-xep-hang` | Không | `?limit=50` | `NguoiDungRutGon[]` |

### 3.3. Quan hệ bạn bè (`QUAN_HE_BAN_BE`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/ban-be` | `[Auth]` | `?trang_thai=DA_KET_BAN` | `QuanHeBanBe[]` *(kèm thông tin kỳ thủ)* |
| `POST` | `/ban-be/gui-loi-moi` | `[Auth]` | `{ nguoi_nhan_id }` | `QuanHeBanBe` *(BE chuẩn hóa `nguoi_dung_id_1 < nguoi_dung_id_2`, gán `nguoi_gui_id`)* |
| `PATCH` | `/ban-be/:id/phan-hoi` | `[Auth]` | `{ trang_thai: "DA_KET_BAN" \| "DA_TU_CHOI" \| "DA_CHAN" }` | `QuanHeBanBe` *(cập nhật `phan_hoi_luc`)* |
| `DELETE` | `/ban-be/:id` | `[Auth]` | — | `{ ok: true }` |

### 3.4. Phòng chơi & Thành viên (`PHONG_CHOI`, `THANH_VIEN_PHONG`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/phong-choi` | Không | `?q=&con_cho=true&loai_phong=&trang_thai=` | `PhongChoi[]` |
| `GET` | `/phong-choi/:ma_phong` | Không | — | `PhongChoiChiTiet` *(kèm `thanh_vien[]`)* |
| `POST` | `/phong-choi` | `[Auth]` | `{ ten_phong, loai_phong, mat_khau?, thoi_gian_moi_ben_giay, cong_them_moi_nuoc_giay? }` | `PhongChoiChiTiet` *(tự sinh `ma_phong`, thêm chủ phòng vào `THANH_VIEN_PHONG`)* |
| `POST` | `/phong-choi/:ma_phong/tham-gia` | `[Auth]` | `{ mat_khau?, vai_tro?: "NGUOI_CHOI" \| "KHAN_GIA", ben_co_mong_muon? }` | `PhongChoiChiTiet` *(`403` nếu sai mật khẩu)* |
| `PATCH` | `/phong-choi/:ma_phong/san-sang` | `[Auth]` | `{ san_sang, ben_co_mong_muon? }` | `ThanhVienPhong` |
| `POST` | `/phong-choi/:ma_phong/roi` | `[Auth]` | — | `{ ok: true }` *(cập nhật `roi_luc`, `trang_thai = DA_ROI`)* |
| `DELETE` | `/phong-choi/:ma_phong` | `[Auth]` | — | `{ ok: true }` *(chỉ `CHU_PHONG`; cập nhật `dong_luc`)* |

> `:ma_phong` trên URL dùng dạng không có dấu `#` (vd: `CT-4082`).

### 3.5. Lời mời vào phòng (`LOI_MOI_PHONG`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/loi-moi-phong` | `[Auth]` | `?loai=nhan\|gui&trang_thai=CHO_PHAN_HOI` | `LoiMoiPhong[]` |
| `POST` | `/phong-choi/:ma_phong/loi-moi` | `[Auth]` | `{ nguoi_nhan_id }` | `LoiMoiPhong` |
| `PATCH` | `/loi-moi-phong/:id/phan-hoi` | `[Auth]` | `{ trang_thai: "DA_CHAP_NHAN" \| "DA_TU_CHOI" }` | `LoiMoiPhong` *(nếu chấp nhận thì tự thêm vào `THANH_VIEN_PHONG`)* |

### 3.6. Ván cờ / Bàn cờ đã lưu (`BAN_CO_DA_LUU`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/ban-co-da-luu` | `[Auth]` | `?q=&la_cong_khai=` | `BanCoDaLuu[]` *(chỉ lấy bản ghi `xoa_luc IS NULL`)* |
| `GET` | `/ban-co-da-luu/:id` | Không | — | `BanCoDaLuu` *(nếu `la_cong_khai = false` thì yêu cầu `[Auth]` chính chủ)* |
| `POST` | `/ban-co-da-luu` | `[Auth]` | `{ tran_co_id?, phong_choi_id?, tieu_de, mo_ta?, ma_fen, ben_dang_di, thoi_gian_do_con_lai_ms, thoi_gian_den_con_lai_ms, la_cong_khai }` | `BanCoDaLuu` |
| `PATCH` | `/ban-co-da-luu/:id` | `[Auth]` | `{ tieu_de?, mo_ta?, la_cong_khai? }` | `BanCoDaLuu` |
| `DELETE` | `/ban-co-da-luu/:id` | `[Auth]` | — | `{ ok: true }` *(xóa mềm: gán `xoa_luc`)* |

### 3.7. Trận cờ, Người chơi & Nước đi (`TRAN_CO`, `NGUOI_CHOI_TRAN`, `NUOC_DI`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/tran-co/truc-tiep` | Không | — | `TranCoChiTiet[]` *(màn hình Xem trực tiếp)* |
| `GET` | `/tran-co/lich-su` | `[Auth]` | `?limit=20&offset=0` | `TranCoChiTiet[]` *(các trận user đã chơi)* |
| `GET` | `/tran-co/:id` | Không | — | `TranCoChiTiet` *(kèm `nguoi_choi[]` và `nuoc_di[]`)* |
| `POST` | `/tran-co` | `[Auth]` | `{ phong_choi_id?, ban_co_da_luu_id?, che_do, co_tinh_diem_xep_hang, thoi_gian_ban_dau_moi_ben_giay, cong_them_moi_nuoc_giay, ben_co_nguoi_tao?, do_kho_may? }` | `TranCoChiTiet` *(tạo `TRAN_CO` + 2 dòng `NGUOI_CHOI_TRAN`)* |
| `GET` | `/tran-co/:id/nuoc-di` | Không | `?tu_nuoc=1` | `NuocDi[]` |
| `POST` | `/tran-co/:id/nuoc-di` | `[Auth]` | `{ phien_ban, hang_xuat_phat, cot_xuat_phat, hang_dich, cot_dich }` | `{ nuoc_di: NuocDi, tran_co: TranCo }` *(`409` nếu lệch `phien_ban`, `400` nếu nước đi phạm luật)* |
| `POST` | `/tran-co/:id/hoan-nuoc` | `[Auth]` | `{ phien_ban }` | `{ tran_co: TranCo }` *(dùng cho chế độ `VOI_MAY` hoặc được đối thủ đồng ý)* |
| `POST` | `/tran-co/:id/dau-hang` | `[Auth]` | — | `TranCoChiTiet` *(BE tự tính & ghi `LICH_SU_DIEM` nếu `co_tinh_diem_xep_hang = true`)* |
| `POST` | `/tran-co/:id/hoa` | `[Auth]` | `{ hanh_dong: "DE_NGHI" \| "DONG_Y" \| "TU_CHOI" }` | `TranCoChiTiet` |

> **Lưu ý chống gian lận & đồng bộ:** BE tự xác thực nước đi trên `ma_fen_hien_tai`, tự tính `thoi_gian_suy_nghi_ms`, `thoi_gian_con_lai_ms`, `ma_quan_bi_an`, `so_nuoc_di`, và tăng `phien_ban = phien_ban + 1` trong cùng **1 transaction DB**.

### 3.8. Tin nhắn (`TIN_NHAN`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/tin-nhan` | `[Auth]` | `?kenh_chat=PHONG\|TRAN\|RIENG&phong_choi_id=&tran_co_id=&nguoi_dung_id=&limit=50` | `TinNhan[]` *(chỉ lấy `xoa_luc IS NULL`)* |
| `POST` | `/tin-nhan` | `[Auth]` | `{ kenh_chat, phong_choi_id?, tran_co_id?, nguoi_nhan_id?, loai_tin_nhan?, noi_dung }` | `TinNhan` |
| `DELETE` | `/tin-nhan/:id` | `[Auth]` | — | `{ ok: true }` *(xóa mềm: gán `xoa_luc`)* |

### 3.9. Cuộc gọi video (`CUOC_GOI_VIDEO`)

| Method | Endpoint | Auth | Query / Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/phong-choi/:ma_phong/cuoc-goi-video` | `[Auth]` | — | `CuocGoiVideo[]` |
| `POST` | `/cuoc-goi-video` | `[Auth]` | `{ phong_choi_id, nguoi_nhan_id }` | `CuocGoiVideo` *(`trang_thai = DANG_GOI`)* |
| `PATCH` | `/cuoc-goi-video/:id` | `[Auth]` | `{ trang_thai: "DANG_DIEN_RA" \| "DA_TU_CHOI" \| "DA_KET_THUC" \| "NHO_MAY" }` | `CuocGoiVideo` *(BE tự ghi `bat_dau_luc` / `ket_thuc_luc`)* |

---

## 4. Cấu trúc JSON các đối tượng chính

### `NguoiDung` (ẩn `mat_khau_hash`)
```json
{
  "id": "101",
  "ten_dang_nhap": "minhkhoi",
  "email": "minhkhoi@kydai.vn",
  "ten_hien_thi": "Minh Khôi",
  "anh_dai_dien_url": null,
  "diem_xep_hang": 1640,
  "tong_so_tran": 68,
  "so_tran_thang": 42,
  "so_tran_hoa": 9,
  "so_tran_thua": 17,
  "trang_thai": "HOAT_DONG",
  "tao_luc": "2026-10-01T08:00:00Z",
  "cap_nhat_luc": "2027-01-01T08:30:00Z",
  "dang_nhap_cuoi_luc": "2027-01-01T08:30:00Z"
}
```

### `PhongChoi` (ẩn `mat_khau_hash`)
```json
{
  "id": "12",
  "ma_phong": "CT-4082",
  "ten_phong": "Kỳ đài giao hữu buổi tối",
  "nguoi_tao_id": "101",
  "loai_phong": "CONG_KHAI",
  "co_mat_khau": false,
  "trang_thai": "DANG_CHO",
  "thoi_gian_moi_ben_giay": 900,
  "cong_them_moi_nuoc_giay": 0,
  "tao_luc": "2027-01-01T08:00:00Z",
  "het_han_luc": "2027-01-01T10:00:00Z",
  "dong_luc": null
}
```

### `TranCo`
```json
{
  "id": "501",
  "phong_choi_id": "12",
  "ban_co_da_luu_id": null,
  "so_van": 1,
  "che_do": "TRUC_TUYEN",
  "trang_thai": "DANG_DIEN_RA",
  "co_tinh_diem_xep_hang": true,
  "ben_dang_di": "DO",
  "ben_thang": null,
  "ly_do_ket_thuc": null,
  "thoi_gian_ban_dau_moi_ben_giay": 900,
  "cong_them_moi_nuoc_giay": 0,
  "thoi_gian_do_con_lai_ms": 884200,
  "thoi_gian_den_con_lai_ms": 900000,
  "luot_bat_dau_luc": "2027-01-01T08:31:00Z",
  "ma_fen_hien_tai": "rnbakabnr/9/1c5c1/p1p1p1p1p/9/9/P1P1P1P1P/1C5C1/9/RNBAKABNR w - - 0 1",
  "so_nuoc_di": 0,
  "phien_ban": 1,
  "bat_dau_luc": "2027-01-01T08:31:00Z",
  "ket_thuc_luc": null,
  "tao_luc": "2027-01-01T08:31:00Z",
  "cap_nhat_luc": "2027-01-01T08:31:00Z"
}
```

### `NuocDi`
```json
{
  "id": "9001",
  "tran_co_id": "501",
  "nguoi_choi_tran_id": "701",
  "so_thu_tu": 1,
  "ma_quan_co": "rC",
  "hang_xuat_phat": 7,
  "cot_xuat_phat": 7,
  "hang_dich": 7,
  "cot_dich": 4,
  "ma_quan_bi_an": null,
  "thoi_gian_suy_nghi_ms": 3400,
  "thoi_gian_con_lai_ms": 896600,
  "tao_luc": "2027-01-01T08:31:03Z"
}
```

### `LichSuDiem`
```json
{
  "id": "301",
  "nguoi_dung_id": "101",
  "tran_co_id": "501",
  "diem_truoc": 1640,
  "thay_doi_diem": 14,
  "diem_sau": 1654,
  "ly_do": "THANG_TRAN_XEP_HANG",
  "tao_luc": "2027-01-01T08:50:00Z"
}
```

### `BanCoDaLuu`
```json
{
  "id": "88",
  "nguoi_dung_id": "101",
  "tran_co_id": "501",
  "phong_choi_id": "12",
  "tieu_de": "Khai cuộc Pháo Đầu",
  "mo_ta": "Thế cờ trung cuộc ở nước thứ 16",
  "ma_fen": "rnbakabnr/9/1c5c1/p1p1p1p1p/9/9/P1P1P1P1P/1C2C4/9/RNBAKABNR b - - 1 1",
  "ben_dang_di": "DEN",
  "thoi_gian_do_con_lai_ms": 745000,
  "thoi_gian_den_con_lai_ms": 790000,
  "la_cong_khai": false,
  "tao_luc": "2027-01-01T08:40:00Z",
  "cap_nhat_luc": "2027-01-01T08:40:00Z",
  "xoa_luc": null
}
```

---

## 5. Socket.IO Events (Thời gian thực)

| Nhóm | Chiều | Event | Payload |
| --- | --- | --- | --- |
| Phòng | FE → BE | `phong:vao` | `{ ma_phong }` |
| Phòng | FE → BE | `phong:roi` | `{ ma_phong }` |
| Phòng | BE → FE | `phong:cap_nhat` | `PhongChoiChiTiet` |
| Lời mời | BE → FE | `loi_moi:moi` | `LoiMoiPhong` |
| Trận | FE → BE | `tran:di_nuoc` | `{ tran_co_id, phien_ban, hang_xuat_phat, cot_xuat_phat, hang_dich, cot_dich }` |
| Trận | BE → FE | `tran:da_di_nuoc` | `{ nuoc_di: NuocDi, tran_co: TranCo }` |
| Trận | BE → FE | `tran:loi_nuoc_di` | `{ ma_loi, thong_bao, phien_ban_hien_tai }` |
| Trận | FE → BE | `tran:de_nghi_hoa` | `{ tran_co_id }` |
| Trận | BE → FE | `tran:ket_thuc` | `{ tran_co: TranCo, lich_su_diem: LichSuDiem[] }` |
| Chat | FE → BE | `tin_nhan:gui` | `{ kenh_chat, phong_choi_id?, tran_co_id?, nguoi_nhan_id?, noi_dung }` |
| Chat | BE → FE | `tin_nhan:moi` | `TinNhan` |
| Video (WebRTC) | FE → BE | `video:goi` | `{ phong_choi_id, nguoi_nhan_id, sdp_offer }` |
| Video (WebRTC) | BE → FE | `video:cuoc_goi_den` | `{ cuoc_goi: CuocGoiVideo, sdp_offer }` |
| Video (WebRTC) | FE → BE | `video:tra_loi` | `{ cuoc_goi_id, sdp_answer }` |
| Video (WebRTC) | FE ↔ BE | `video:ice_candidate` | `{ cuoc_goi_id, candidate }` |
| Video (WebRTC) | FE ↔ BE | `video:ket_thuc` | `{ cuoc_goi_id }` |

---

## 6. Ghi chú đồng bộ giữa ERD mới và Frontend hiện tại

Khi nối API này vào `src/` của React hiện tại, chỉ cần tạo thêm 1 lớp adapter nhỏ (vd: `src/lib/api.ts`) để quy đổi:
- **`ma_fen` ↔ `Board` (mảng `10 × 9`):** Viết 2 hàm `fenToBoard(ma_fen)` và `boardToFen(board, ben_dang_di)`.
- **`ben_dang_di` (`"DO" | "DEN"`) ↔ `Side` (`"r" | "b"`)**.
- **`thoi_gian_*_ms` / `_giay` ↔ đồng hồ giây hiển thị trên `MatchArenaView`**.
- **Tên trường `snake_case` của API ↔ interface hiện có trong `src/lib/data.ts`** (hoặc cập nhật dần `src/lib/data.ts` sang dùng trực tiếp schema ERD).
