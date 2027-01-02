# Co Tuong - Server (ASP.NET Core)

Backend game Co Tuong: REST API + SignalR (realtime nuoc di, chat, presence) + EF Core + MySQL 8.

## Yeu cau

- .NET SDK 10.0
- MySQL 8.0+ (native, khuyen nghi) hoac Docker
- Git

## Cai dat lan dau

### 1. Clone & restore tool

```powershell
git clone <repo-url>
cd Server
dotnet tool restore    # restore dotnet-ef local tool
```

### 2. Cai MySQL & tao database

- Cai MySQL Server 8.0 (MySQL Installer). Ghi lai **root password** luc cai.
- Tao database `co_tuong` (co the de `dotnet ef database update` tu tao, xem buoc 4).

### 3. Cau hinh secrets (KHONG commit len git)

Xem danh sach key can thiet trong `secrets.example.json`, roi set tung key:

```powershell
cd Server
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=co_tuong;Uid=root;Pwd=<MAT_KHAU_MYSQL_CUA_BAN>"
dotnet user-secrets set "Jwt:Key" "<KEY_BI_MAT_TOI_THIEU_32_KY_TU>"

# Tuy chon: cau hinh SMTP de nhan OTP that qua email (khong config thi OTP log ra console)
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
dotnet user-secrets set "Smtp:Port" "587"
dotnet user-secrets set "Smtp:User" "<EMAIL_CUA_BAN>"
dotnet user-secrets set "Smtp:Pass" "<APP_PASSWORD>"
dotnet user-secrets set "Smtp:From" "<EMAIL_CUA_BAN>"
```

> **Neu Gmail khong lay duoc App Password** (vd: Workspace bi chan, chua bat 2FA):
> dung **Brevo** (mien phi 300 email/ngay, khong can App Password):
> dang ky tai https://brevo.com -> muc **SMTP & API** -> tao **SMTP Key** (dang `xsmtpsib-...`),
> roi set:
> ```powershell
> dotnet user-secrets set "Smtp:Host" "smtp-relay.brevo.com"
> dotnet user-secrets set "Smtp:Port" "587"
> dotnet user-secrets set "Smtp:User" "<EMAIL_DANG_KY_BREVO>"
> dotnet user-secrets set "Smtp:Pass" "<SMTP_KEY_vd_xsmtpsib-xxxx>"
> dotnet user-secrets set "Smtp:From" "<EMAIL_DANG_KY_BREVO>"
> ```
> Khong config Smtp:* nao -> OTP chi log ra console server, API van chay binh thuong.

Kiem tra lai:

```powershell
dotnet user-secrets list
```

> Secrets luu tai `%APPDATA%\Microsoft\UserSecrets\co-tuong-server-dev\secrets.json` — ngoai repo, moi may moi nguoi tu quan ly. Khong dua password that vao `appsettings*.json`.

### 4. Tao cau truc database

```powershell
dotnet dotnet-ef database update
```

Lenh nay tu tao database `co_tuong` (neu chua co) + apply migration `InitialCreate` (13 bang).

### 5. Chay server

```powershell
dotnet run
```

- API: `http://localhost:5122`
- Swagger UI: `http://localhost:5122/swagger` (chi o Development)
- Bind `0.0.0.0` → may khac trong LAN goi duoc `http://<IP-may>:5122`

## Cau truc thu muc

```
Server/
├── Controllers/     # REST API
├── Models/          # Entities + Enums + AppDbContext (EF Core)
├── Migrations/      # EF Core migrations
├── Hubs/            # SignalR hubs (game, chat) - dang trong
├── Services/        # Business logic - dang trong
├── Dtos/            # Request/response DTOs - dang trong
├── Program.cs
├── secrets.example.json  # Danh sach secret can set (ban mau)
└── README.md
```

## Thanh phan chinh

| Bang | Mo ta |
|---|---|
| nguoi_dung | Tai khoan, ho so, diem xep hang |
| phien_dang_nhap | Refresh token / quan ly phien |
| quan_he_ban_be | Ket ban, loi moi |
| phong_choi | Lobby / phong cho |
| thanh_vien_phong | Thanh vien phong, vai tro, san sang |
| loi_moi_phong | Loi moi vao phong |
| ban_co_da_luu | Ban co da luu (resume) |
| tran_co | Van dau, dong ho, FEN hien tai |
| nguoi_choi_tran | Nguoi/may choi trong tran |
| nuoc_di | Tung nuoc di (replay/audit) |
| lich_su_diem | Lich su bien dong Elo |
| tin_nhan | Chat 4 kenh |
| cuoc_goi_video | Metadata cuoc goi video |

## Troubleshooting

- **`Thieu ConnectionStrings:DefaultConnection`** → chua chay `dotnet user-secrets set` (buoc 3)
- **Khong connect duoc MySQL** → kiem tra service MySQL80 dang chay, dung port 3306, dung password
- **CHECK constraint loi khi insert** → DB phai la MySQL 8.0.16+ (ban 8.0.46 OK)
- **May khac trong LAN khong goi duoc** → mo port 5122 trong Windows Firewall
