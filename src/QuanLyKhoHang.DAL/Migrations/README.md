# Migration dùng chung

Thành viên 1 quản lý thư mục này. Migration đầu tiên là `InitialCreate`, có năm
bảng nghiệp vụ theo [thiết kế database](../../../docs/kien-truc-va-database.md)
và model snapshot. `BaoCao` không được tạo thành bảng.

## Áp dụng migration có sẵn

Từ thư mục gốc repository, sau khi cài MySQL 8.4 và cấu hình biến môi trường
`QUANLYKHO_CONNECTION_STRING` theo [hướng dẫn](../../../docs/huong-dan-cai-dat.md):

```powershell
dotnet tool restore
dotnet restore QuanLyKhoHang.sln
dotnet build QuanLyKhoHang.sln --configuration Release --no-restore
dotnet ef database update --project src/QuanLyKhoHang.DAL --startup-project src/QuanLyKhoHang.DAL --configuration Release --no-build
```

DAL có design-time factory nên công cụ không cần chạy Windows Forms, dùng được
trên macOS/Linux. Chạy lại `database update` khi đã cập nhật không tạo lại bảng.

## Khi đổi schema

Chỉ TV1 tạo migration sau khi nhóm thống nhất Entity/mapping. Build lại DAL,
sau đó dùng `dotnet ef migrations add <TenMigration>` với cùng các tham số
`--project`, `--startup-project`, `--configuration` như trên. Đọc migration/SQL
sinh ra và thử trên database riêng trước khi bàn giao.

- Commit cả migration, file Designer và model snapshot.
- Các thành viên còn lại áp dụng migration có sẵn; không tạo migration song song.
- Không dùng `EnsureCreated()` cho database ứng dụng sử dụng Migration.
- Không chỉnh/xóa migration đã được nhóm áp dụng để xử lý thay đổi schema mới.
- Không commit connection string thật hoặc mật khẩu.
- `InitialCreate` đặt charset/collation database trước khi tạo bảng vì provider
  chưa xuất phần annotation đó thành SQL. DAL có alias cho extension MySQL để
  snapshot tự sinh biên dịch được mà không xung đột `UseCollation` của EF Core.
