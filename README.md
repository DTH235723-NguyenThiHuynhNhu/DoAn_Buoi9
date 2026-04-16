# Do an Quan ly nhan su nha nuoc (Tien luong)

Ung dung WinForms quan ly nhan su, cham cong, tinh luong, bao hiem, phu cap va bao cao thong ke.

## 1) Cong nghe
- .NET 8 WinForms (`net8.0-windows`)
- Entity Framework Core + SQL Server
- ClosedXML (import/export Excel)
- ReportViewer/RDLC (bao cao)

## 2) Yeu cau moi truong
- Windows 10/11
- Visual Studio 2022 (co workload .NET Desktop Development)
- SQL Server Express (khuyen nghi `.\SQLEXPRESS`)
- .NET SDK 8

## 3) Cau hinh CSDL
- Chuoi ket noi dang dung:
  - `DoAnB9/QuanLyNhanSu/Data/QLNSDbContext.cs`
  - `DoAnB9/QuanLyNhanSu/App.config`
- Ten CSDL mac dinh: `QuanLyNhanSu`

Neu can doi server/database, sua dong ket noi o 2 file tren de dong nhat.

## 4) Chay du an
1. Mo solution `DoAnB9/QuanLyNhanSu.sln` bang Visual Studio.
2. Dam bao SQL Server dang chay.
3. Build solution.
4. Chay app (`F5`).

## 5) Tai khoan mac dinh
- Username: `admin`
- Password: `123`

Tai khoan duoc seed trong `QLNSDbContext.Seed()`. Nen doi mat khau sau khi dang nhap lan dau.

## 6) Kiem thu nghiep vu
- Xem checklist chi tiet tai:
  - `DoAnB9/QuanLyNhanSu/TEST_CHECKLIST.md`

Checklist bao gom cac luong:
- Nhan vien (do tuoi, CCCD, SDT...)
- Cham cong ngay (gio vao < gio ra)
- Bang cham cong thang
- Luong co ban
- Bang luong

## 7) Dong goi phan mem (Publish)
- Publish profile da tao: `DoAnB9/QuanLyNhanSu/Properties/PublishProfiles/FolderProfile.pubxml`
- Cau hinh:
  - `Release`
  - `win-x64`
  - `SelfContained=true` (co the chay tren may khong cai .NET SDK)
- Thu muc output mac dinh:
  - `D:/DoAn_Buoi9/publish/QuanLyNhanSu`

Lenh publish:
- `dotnet publish "DoAnB9/QuanLyNhanSu/QuanLyNhanSu.csproj" -c Release -p:PublishProfile=FolderProfile`

File chay chinh sau khi publish:
- `D:/DoAn_Buoi9/publish/QuanLyNhanSu/QuanLyNhanSu.exe`
