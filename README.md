# Kỳ Đài — Cờ Tướng Chuẩn

Ứng dụng web chơi Cờ Tướng (React + TypeScript + Vite + Tailwind CSS v4). Toàn bộ dữ liệu (hồ sơ kỳ thủ, phòng chơi, ván cờ đã lưu, lịch sử đấu) được lưu trực tiếp trong trình duyệt bằng `localStorage`, không cần cài đặt database hay API key.

## Yêu cầu
- **Node.js** phiên bản 20+ (khuyến nghị LTS)
- **Visual Studio Code**

## Cách chạy trên VS Code

1. Giải nén thư mục dự án và mở bằng **VS Code** (`File -> Open Folder...`).
2. Mở Terminal trong VS Code (`Ctrl + \`` hoặc `Terminal -> New Terminal`).
3. Cài đặt thư viện:
   ```bash
   npm install
   ```
4. Khởi động máy chủ phát triển:
   ```bash
   npm run dev
   ```
5. Mở trình duyệt truy cập địa chỉ: **http://localhost:3000**

## Các lệnh khác

| Lệnh | Công dụng |
| --- | --- |
| `npm run build` | Đóng gói bản production vào thư mục `dist/` |
| `npm run preview` | Chạy thử bản production sau khi build |
| `npm run lint` | Kiểm tra lỗi TypeScript |
| `npm run clean` | Xóa thư mục `dist/` |

## Cấu trúc dự án

```text
src/
├── App.tsx                 # Điều hướng 8 màn hình & lưu trạng thái localStorage
├── index.css               # Cấu hình giao diện Tailwind CSS v4
├── main.tsx                # Điểm khởi chạy React
├── components/
│   ├── AppShell.tsx        # Thanh điều hướng bên trái
│   ├── Modal.tsx           # Hộp thoại dùng chung
│   └── XiangqiBoard.tsx    # Bàn cờ 9x10 tương tác (SVG)
├── lib/
│   ├── ai.ts               # Máy AI (Dễ / Trung bình / Khó)
│   ├── data.ts             # Kiểu dữ liệu & dữ liệu mẫu ban đầu
│   ├── sound.ts            # Âm thanh quân cờ (Web Audio API)
│   └── xiangqi.ts          # Luật chơi Cờ Tướng & ký hiệu nước đi tiếng Việt
└── views/
    ├── AIMatchView.tsx     # Đánh với máy (AI)
    ├── AuthView.tsx        # Đăng nhập / Đăng ký OTP / Quên mật khẩu
    ├── LiveBroadcastView.tsx # Xem trực tiếp & tua lại từng nước đi
    ├── LobbyView.tsx       # Sảnh phòng chơi
    ├── MatchArenaView.tsx  # Đấu trường cờ tướng
    ├── ProfileView.tsx     # Hồ sơ kỳ thủ
    ├── SavedGamesView.tsx  # Ván cờ đã lưu
    └── WaitingRoomView.tsx # Phòng chờ & mời bạn
```
