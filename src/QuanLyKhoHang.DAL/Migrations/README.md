# Migration dùng chung

Thành viên 1 quản lý thư mục này. Hiện chưa cài EF Core, chưa có migration
và chưa tạo database.

Chỉ tạo migration sau khi cả nhóm duyệt năm Entity, quan hệ và mapping trong
[thiết kế database](../../../docs/kien-truc-va-database.md).

- Dùng một `AppDbContext` ở project DAL.
- Thống nhất phiên bản EF Core và provider MySQL tương thích trước khi thêm package.
- Tạo design-time factory ở DAL để công cụ EF khởi tạo được context khi GUI chạy trên Windows.
- Chạy `dotnet ef` với `--project src/QuanLyKhoHang.DAL` sau khi TV1 hoàn thành thiết lập.
- Commit cả migration và model snapshot trong cùng Pull Request.
- Các thành viên còn lại cập nhật nhánh và áp dụng migration có sẵn; không tự tạo migration song song.
- Không dùng `EnsureCreated()` cùng với quy trình Migration.
- Mỗi máy dùng MySQL riêng với database tên `QuanLyKhoHang`; không commit tài khoản thật.
