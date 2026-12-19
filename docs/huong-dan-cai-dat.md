# Cài đặt và chạy dự án

## 1. Môi trường thống nhất

| Thành phần | Quy ước |
| --- | --- |
| Hệ điều hành chạy GUI | Windows 10/11 được .NET 10 hỗ trợ |
| IDE | Visual Studio 2026, workload `.NET desktop development` |
| SDK | .NET 10 ổn định; `global.json` cho phép các feature band 10.0 |
| GUI | `net10.0-windows`, Windows Forms |
| BUS, DAL, Entity | `net10.0` |
| Database dự kiến | MySQL 8.4, schema `QuanLyKhoHang`, mỗi người một database cục bộ |
| ORM | EF Core Code First; TV1 chốt provider MySQL và phiên bản tương thích |

Lựa chọn .NET 10 cho khung dự án dựa trên SDK hiện có và hướng dẫn
[tạo WinForms của Microsoft](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/get-started/create-app-visual-studio).
Xem [yêu cầu SDK/Visual Studio](https://learn.microsoft.com/en-us/dotnet/core/install/windows).
Nếu nhóm dùng phiên bản khác, TV1 điều chỉnh đồng bộ cả bốn project và tài liệu
trong một Pull Request trước khi phát triển chức năng.

## 2. Clone và build

```powershell
git clone https://github.com/kaofuij/quanlykho.git
cd quanlykho
dotnet --version
dotnet restore QuanLyKhoHang.sln
dotnet build QuanLyKhoHang.sln --no-restore
```

Trên Visual Studio: mở solution, chọn `QuanLyKhoHang.GUI` làm Startup Project,
sau đó nhấn F5. Hoặc chạy từ thư mục gốc trên Windows:

```powershell
dotnet run --project src/QuanLyKhoHang.GUI
```

Kết quả ở giai đoạn khung: cửa sổ chính rỗng. Chưa có menu hoặc kết nối database.
Các Form chức năng đã có cặp `.cs` và `.Designer.cs` để mở bằng Form Designer.
Thêm control bằng Designer; viết sự kiện/nghiệp vụ gọi BUS trong file `.cs`.

## 3. Làm việc trên macOS/Linux

Các tầng Entity/BUS/DAL build được trên .NET 10. GUI có `EnableWindowsTargeting`
để cho phép biên dịch chéo khi tải được gói Windows Desktop reference từ NuGet.
Chạy GUI và dùng WinForms Designer vẫn cần Windows. Không xem build trên macOS
là bằng chứng giao diện đã chạy đúng.

## 4. Thiết lập MySQL và EF Core — công việc của TV1

Khung hiện **chưa cài package EF Core/provider**, `AppDbContext` là lớp rỗng,
không phải `DbContext`. Không chạy lệnh migration trước khi hoàn thành phần này.

1. Cả nhóm hoàn thiện và duyệt năm Entity, khóa và navigation properties.
2. TV1 chọn một provider MySQL có hỗ trợ EF Core 10 và MySQL 8.4; chốt phiên bản
   cụ thể, thêm các package EF/provider/Design tương thích vào DAL và commit `.csproj`.
3. Thay khung `AppDbContext` bằng lớp kế thừa `DbContext`, thêm DbSet và mapping
   theo [thiết kế dữ liệu](kien-truc-va-database.md).
4. Thống nhất cách khởi tạo context, vòng đời context và cách BUS gọi DAO;
   dùng context riêng cho mỗi đơn vị công việc, không dùng một context tĩnh toàn ứng dụng.
5. Bổ sung cách nạp connection string từ cấu hình cục bộ/biến môi trường,
   kiểm tra lỗi thiếu cấu hình và ghi hướng dẫn cụ thể tại đây.
6. Thêm design-time factory trong DAL và local tool manifest pin phiên bản `dotnet-ef`.
7. Tạo migration đầu tiên sau khi Entity đã được ghép; thử trên database mới,
   commit migration/model snapshot và cập nhật lệnh chạy chính xác.

`GUI/App.config` hiện là khung theo tài liệu gốc, **chưa có mã đọc connection
string**. Không giả định chỉnh file này đã cấu hình được EF Core. Không đưa mật khẩu
thật vào file được Git quản lý; các file `*.local.config` và `appsettings.Local.json`
đã được bỏ qua trong `.gitignore` nếu nhóm chọn cách dùng file cục bộ.

Chưa cần MySQL để build hoặc mở cửa sổ khung. Cần MySQL sau khi tích hợp DAL.

## 5. Kiểm tra trước khi bàn giao

- `dotnet restore QuanLyKhoHang.sln` và `dotnet build QuanLyKhoHang.sln --no-restore` thành công.
- Trên Windows, mở được Form của phần mình và thử các thao tác thực tế.
- Hoàn thành các ca kiểm thử liên quan trong [kiểm thử tích hợp](kiem-thu-tich-hop.md).
- Ghi kết quả thật vào Pull Request; phân biệt phần đã kiểm tra và phần còn chờ tích hợp.
