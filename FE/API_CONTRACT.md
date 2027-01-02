# API Contract — Kỳ Đài (Cờ Tướng Chuẩn)

Tài liệu thống nhất giao tiếp giữa **Frontend** (React + TypeScript + Vite) và **Backend** (Node.js/Express + Socket.IO + MySQL), bám sát các kiểu dữ liệu trong `src/lib/data.ts` và `src/lib/xiangqi.ts`.

## 1. Quy ước chung

- **Base URL (dev):** `http://localhost:4000/api`
- **Định dạng dữ liệu:** JSON (`Content-Type: application/json`)
- **Quy ước đặt tên trường:** `camelCase` (`timeMinutes`, `movesCount`, `eloDelta`, ...)
- **Xác thực:** Các endpoint có đánh dấu `[Auth]` yêu cầu header:
  ```http
  Authorization: Bearer <jwt_token>
  ```
- **Định dạng lỗi chuẩn (`400 / 401 / 403 / 404 / 500`):**
  ```json
  {
    "message": "Mô tả lỗi bằng tiếng Việt"
  }
  ```
- **Bảo mật:** Mật khẩu tài khoản và mật khẩu phòng phải được băm bằng `bcrypt` phía Backend. Không bao giờ trả trường `password` về cho Frontend.

---

## 2. REST API Endpoints

### 2.1. Xác thực (`AuthView`)

| Method | Endpoint | Auth | Request Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `POST` | `/auth/login` | Không | `{ email, password }` | `{ token, user: UserProfile }` |
| `POST` | `/auth/register` | Không | `{ name, email, password }` | `{ message }` *(gửi mã OTP qua email)* |
| `POST` | `/auth/verify-otp` | Không | `{ email, otp }` | `{ token, user: UserProfile }` |
| `POST` | `/auth/forgot-password` | Không | `{ email }` | `{ message }` |

### 2.2. Hồ sơ & Lịch sử đấu (`ProfileView`)

| Method | Endpoint | Auth | Request Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/users/me` | `[Auth]` | — | `UserProfile` |
| `PATCH` | `/users/me` | `[Auth]` | `{ name, bio }` | `UserProfile` |
| `PATCH` | `/users/me/password` | `[Auth]` | `{ oldPassword, newPassword }` | `{ ok: true }` |
| `GET` | `/matches/history` | `[Auth]` | — | `MatchHistoryRow[]` |
| `POST` | `/matches/history` | `[Auth]` | `{ opponent, opponentElo, side, movesCount, outcome }` | `{ match: MatchHistoryRow, user: UserProfile }` *(BE tự tính `eloDelta`)* |

### 2.3. Sảnh phòng chơi (`LobbyView`, `WaitingRoomView`)

| Method | Endpoint | Auth | Query / Request Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/rooms` | Không | `?q=&openOnly=true` | `RoomItem[]` |
| `POST` | `/rooms` | `[Auth]` | `{ name, timeMinutes, password? }` | `RoomItem` |
| `POST` | `/rooms/:code/join` | `[Auth]` | `{ password? }` | `RoomItem` *(trả `403` nếu sai mật khẩu)* |

> Lưu ý: `:code` có thể truyền dạng `CT-4082` (không kèm `#`) trên URL để tránh xung đột ký tự fragment.

### 2.4. Ván cờ đã lưu (`SavedGamesView`, `MatchArenaView`, `AIMatchView`)

| Method | Endpoint | Auth | Request Body | Response (`200/201`) |
| --- | --- | --- | --- | --- |
| `GET` | `/saved-games` | `[Auth]` | — | `SavedGame[]` |
| `POST` | `/saved-games` | `[Auth]` | `Omit<SavedGame, "id" \| "date">` | `SavedGame` |
| `DELETE` | `/saved-games/:id` | `[Auth]` | — | `{ ok: true }` |

### 2.5. Xem trực tiếp (`LiveBroadcastView`)

| Method | Endpoint | Auth | Request Body | Response (`200`) |
| --- | --- | --- | --- | --- |
| `GET` | `/live-tables` | Không | — | `LiveTableData[]` |

---

## 3. Kiểu dữ liệu JSON

### `UserProfile`
```json
{
  "name": "Minh Khôi",
  "initials": "MK",
  "email": "minhkhoi@kydai.vn",
  "bio": "Yêu thích khai cuộc Pháo Đầu và Bình Phong Mã",
  "joinedDate": "tháng 10/2026",
  "elo": 1640,
  "wins": 42,
  "draws": 9,
  "losses": 17,
  "bestStreak": 7,
  "weeklyDelta": 28
}
```

### `RoomItem`
```json
{
  "code": "#CT-4082",
  "name": "Kỳ đài giao hữu buổi tối",
  "host": "Trần Quốc Bảo",
  "time": "15 phút",
  "timeMinutes": 15,
  "players": "1/2",
  "status": "Đang chờ",
  "isPrivate": false
}
```
- `players`: `"1/2"` | `"2/2"`
- `status`: `"Đang chờ"` | `"Đang đấu"`

### `MatchHistoryRow`
```json
{
  "id": "m1",
  "opponent": "Trần Quốc Bảo",
  "opponentElo": 1685,
  "side": "r",
  "movesCount": 34,
  "outcome": "win",
  "eloDelta": 14,
  "date": "28/12/2026"
}
```
- `side`: `"r"` (Đỏ) | `"b"` (Đen)
- `outcome`: `"win"` | `"draw"` | `"loss"`

### `SavedGame`
```json
{
  "id": "saved-1",
  "title": "Khai cuộc Pháo Đầu",
  "mode": "Đấu trực tuyến · #CT-4082",
  "modeType": "pvp",
  "opponent": "Trần Quốc Bảo",
  "movesCount": 8,
  "turn": "r",
  "date": "28/12/2026 · 09:40",
  "board": [[null]],
  "moveHistory": [
    {
      "side": "r",
      "text": "Pháo 2 bình 5",
      "fr": 7,
      "fc": 7,
      "tr": 7,
      "tc": 4,
      "captured": null
    }
  ],
  "capturedByRed": [],
  "capturedByBlack": [],
  "aiDifficulty": "medium"
}
```
- `board`: Mảng 2 chiều kích thước `10 × 9`, mỗi phần tử là `PieceCode` (`"rK"`, `"rA"`, `"rE"`, `"rR"`, `"rC"`, `"rH"`, `"rP"`, `"bK"`, `"bA"`, `"bE"`, `"bR"`, `"bC"`, `"bH"`, `"bP"`) hoặc `null`.
- `modeType`: `"pvp"` | `"ai"`
- `aiDifficulty` (tùy chọn): `"easy"` | `"medium"` | `"hard"`

### `LiveTableData`
```json
{
  "id": 0,
  "roomCode": "#CT-3988",
  "title": "Tàn cuộc Pháo Mã đỉnh cao",
  "redName": "Lê Hoàng Nam",
  "redInitials": "HN",
  "redElo": 1845,
  "blackName": "Phạm Đức Thịnh",
  "blackInitials": "ĐT",
  "blackElo": 1810,
  "redClock": 522,
  "blackClock": 435,
  "viewers": 148,
  "redAdvantagePct": 58,
  "evalText": "Đánh giá: Đỏ ưu thế (+1.4)",
  "statusNote": "Đỏ đang tấn công cánh phải",
  "moves": [{ "fr": 7, "fc": 7, "tr": 7, "tc": 4 }],
  "comments": [{ "author": "Hoàng Tùng", "time": "20:18", "text": "Nước hay!", "isCommentator": false }]
}
```

---

## 4. Socket.IO Events (Thời gian thực)

Kết nối WebSocket tại: `http://localhost:4000` (truyền `{ auth: { token } }` khi kết nối).

| Chiều | Event | Payload | Mô tả |
| --- | --- | --- | --- |
| FE → BE | `room:join` | `{ roomCode }` | Vào kênh phòng chơi hoặc xem trực tiếp |
| FE → BE | `room:ready` | `{ roomCode, isReady }` | Bật/tắt trạng thái sẵn sàng trong phòng chờ |
| BE → FE | `room:updated` | `{ roomCode, seats }` | Cập nhật trạng thái sẵn sàng của 2 người chơi |
| FE → BE | `game:start` | `{ roomCode }` | Bắt đầu ván đấu khi cả hai đã sẵn sàng |
| BE → FE | `game:started` | `{ roomCode, redSeconds, blackSeconds }` | Thông báo bắt đầu và đồng bộ đồng hồ |
| FE → BE | `game:move` | `{ roomCode, fr, fc, tr, tc }` | Gửi nước đi lên server kiểm tra hợp lệ |
| BE → FE | `game:moved` | `{ fr, fc, tr, tc, turn, redSeconds, blackSeconds }` | Phát nước đi đã hợp lệ tới cả phòng & khán giả |
| FE → BE | `game:action` | `{ roomCode, type: "draw" \| "resign" \| "undo" }` | Xin hòa, đầu hàng, hoặc xin đi lại |
| BE → FE | `game:ended` | `{ winner: "r" \| "b" \| "draw", reason }` | Kết thúc ván đấu |
| FE → BE | `chat:send` | `{ roomCode, text }` | Gửi tin nhắn chat trong phòng / bình luận live |
| BE → FE | `chat:message` | `{ id, author, time, text, isCommentator? }` | Phát tin nhắn mới tới cả phòng |
