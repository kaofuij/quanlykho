# Thiết kế và kế hoạch khởi tạo

Ngày: 19/12/2026. Phạm vi đã thống nhất: tạo solution bốn project rỗng,
cấu trúc thư mục và tài liệu cho bốn thành viên; giữ tài liệu gốc trong `docs/`
và đưa lên repository `kaofuij/quanlykho`.

## Lựa chọn thiết kế

Hai phương án đã xem xét: chỉ có thư mục/tài liệu, hoặc có thêm solution và
project rỗng. Chọn phương án thứ hai để thành viên có thể clone và build ngay.
Dùng bốn project theo tài liệu gốc, không chia lại theo công nghệ hoặc theo người.
Các file được giao theo chức năng nên mỗi thành viên có phần GUI/BUS/DAL/Entity.

Khung .NET 10 không có package ngoài và không triển khai nghiệp vụ. Việc cài EF
Core/provider, hoàn thiện Entity và tạo migration thuộc mốc nền tảng do TV1 điều phối.
Hợp đồng phương thức và schema nằm trong tài liệu để nhóm thống nhất khi bắt đầu.

## Các bước bàn giao

1. Chuyển nguyên file Markdown gốc vào `docs/`, kiểm tra SHA-256 không đổi.
2. Tạo `.sln`, bốn `.csproj` và references theo bốn tầng.
3. Tạo năm Form rỗng có Designer, bốn BUS, bốn DAO, sáu model/DTO và khung context.
4. Viết README, hướng dẫn cài đặt, kiến trúc/database, hợp đồng phương thức,
   quy trình Git, bốn file phân công và kịch bản kiểm thử.
5. Restore/build toàn solution, kiểm tra đường dẫn tài liệu và references.
6. Kiểm tra nội dung commit, đẩy `main` lên GitHub, xác nhận commit từ remote.

## Giới hạn nghiệm thu khung

- Build chỉ xác nhận khung biên dịch; chưa kiểm tra nghiệp vụ hoặc MySQL.
- WinForms cần Windows để chạy và kiểm tra Designer. Biên dịch chéo trên macOS
  không thay thế kiểm thử GUI trên Windows.
- Chưa tạo database, migration, tài khoản MySQL hoặc nhánh chức năng của các thành viên.
- Không đánh dấu chức năng hoàn thành trong các checklist phân công.
- Quy trình review PR là quy ước; chưa tự cấu hình branch protection hoặc CI.

## Kết quả xác minh khung

Thực hiện ngày 19/12/2026 trên macOS ARM64 với .NET SDK 10.0.401:

- Restore thành công cả bốn project, gồm Windows Desktop reference cho GUI.
- `dotnet build QuanLyKhoHang.sln --no-restore --configuration Release --disable-build-servers -m:1 -p:UseSharedCompilation=false`:
  thành công, 0 lỗi và 0 cảnh báo.
- Kiểm tra 26 liên kết Markdown cục bộ: không có đường dẫn thiếu.
- Bốn project có đúng tập tham chiếu trực tiếp theo kiến trúc.
- SHA-256 tài liệu gốc, cả file trên đĩa và bản đưa vào Git:
  `9d5ad07daedff3e32341bfb8ef94147a43d1d0d13d4f8d566e023fc0a96fd611`.
- File mới qua kiểm tra whitespace; tài liệu gốc giữ nguyên cả khoảng trắng sẵn có.
- Không đưa `bin/`, `obj/` hoặc cấu hình cục bộ vào commit.

Chưa chạy GUI/Designer trên Windows hoặc kiểm thử MySQL vì lần bàn giao này
chỉ tạo khung; các ca chức năng nằm trong kế hoạch nghiệm thu tiếp theo.
