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
| ORM | EF Core 10.0.12, MySql.EntityFrameworkCore 10.0.12, Code First/Migration |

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

Sau khi cấu hình MySQL ở mục 4, dùng menu bên trái để chuyển giữa Sản phẩm, [Nhập kho](huong-dan-nhap-kho.md), Xuất kho và Thống kê. Phiếu nháp cần được xác nhận trước khi rời màn hình.
Các Form chức năng đã có cặp `.cs` và `.Designer.cs` để mở bằng Form Designer.
Thêm control bằng Designer; viết sự kiện/nghiệp vụ gọi BUS trong file `.cs`.

## 3. Làm việc trên macOS/Linux

Các tầng Entity/BUS/DAL build được trên .NET 10. GUI có `EnableWindowsTargeting`
để cho phép biên dịch chéo khi tải được gói Windows Desktop reference từ NuGet.
Chạy GUI và dùng WinForms Designer vẫn cần Windows. Không xem build trên macOS
là bằng chứng giao diện đã chạy đúng.

## 4. Cấu hình MySQL và áp dụng migration

Nền tảng đã có năm Entity, mapping, `AppDbContext`, factory runtime/design-time,
EF Core/provider MySQL `10.0.12` và migration `InitialCreate`. Công cụ `dotnet-ef`
được pin cùng phiên bản trong `.config/dotnet-tools.json`.

### Kết nối cục bộ

Cài/chạy MySQL 8.4 và tạo tài khoản có quyền tạo/cập nhật schema của mình.
`database update` có thể tạo database nếu tài khoản được cấp quyền tương ứng;
nếu không, nhờ quản trị MySQL tạo sẵn database `QuanLyKhoHang` và cấp quyền trên
schema này. Các lệnh migration có thể thay đổi bảng, cần tài khoản phù hợp.

DAL đọc duy nhất biến môi trường `QUANLYKHO_CONNECTION_STRING`. Mỗi người thay
`YOUR_USER`/`YOUR_PASSWORD` trong ví dụ bằng tài khoản MySQL của máy mình.

PowerShell trên Windows:

```powershell
$env:QUANLYKHO_CONNECTION_STRING = 'Server=127.0.0.1;Port=3306;Database=QuanLyKhoHang;User ID=YOUR_USER;Password=YOUR_PASSWORD;'
```

Terminal macOS/Linux:

```sh
export QUANLYKHO_CONNECTION_STRING='Server=127.0.0.1;Port=3306;Database=QuanLyKhoHang;User ID=YOUR_USER;Password=YOUR_PASSWORD;'
```

Thiết lập trên áp dụng cho terminal hiện tại và các tiến trình được mở từ đó.
Nếu chạy ứng dụng qua Visual Studio, cần cấu hình biến trong môi trường của IDE
hoặc mở IDE từ môi trường đã có biến. Không chỉnh `GUI/App.config` để kết nối;
không có cơ chế tự đọc `.env` hoặc `appsettings.Local.json` trong phiên bản này.

### Tạo/cập nhật database

Chạy từ thư mục gốc repository sau khi thiết lập biến môi trường:

```powershell
dotnet tool restore
dotnet restore QuanLyKhoHang.sln
dotnet build QuanLyKhoHang.sln --configuration Release --no-restore
dotnet ef database update --project src/QuanLyKhoHang.DAL --startup-project src/QuanLyKhoHang.DAL --configuration Release --no-build
dotnet ef migrations list --project src/QuanLyKhoHang.DAL --startup-project src/QuanLyKhoHang.DAL --configuration Release --no-build
```

Dùng DAL làm startup để công cụ không phải chạy WinForms. Trên MySQL sẽ có năm
bảng `SanPham`, `NhapKho`, `ChiTietNhap`, `XuatKho`, `ChiTietXuat` và bảng công cụ
`__EFMigrationsHistory`. Không có bảng `BaoCao`. Chạy lại update sẽ không tạo lại
bảng hoặc thêm một migration trùng.

Database dùng `utf8mb4`/`utf8mb4_0900_ai_ci`; tiền `decimal(15,2)`; mã tự tăng;
khóa ngoại giữ lịch sử bằng `RESTRICT`. Chi tiết xem
[kiến trúc/database](kien-truc-va-database.md) và [quản lý migration](../src/QuanLyKhoHang.DAL/Migrations/README.md).

### Cách dùng trong DAO

```csharp
var factory = AppDbContextFactory.FromEnvironment();
using var context = factory.CreateDbContext();
// Truy vấn/lưu dữ liệu trong DAO; dispose khi xong đơn vị công việc.
```

Factory tạo context mới, không dùng một context tĩnh cho toàn ứng dụng.
Khi lưu phiếu, dùng cùng một context/transaction cho phiếu, mọi chi tiết và tồn.
Các thao tác giữ nhiều dòng sản phẩm cần thống nhất khóa theo thứ tự mã tăng dần.
Chỉ thêm chi tiết vào DbSet không tự cập nhật tồn hoặc kiểm tra xuất vượt tồn.

BUS/DAO/Form sản phẩm đã được triển khai; xem [hướng dẫn chạy sản phẩm](huong-dan-san-pham.md).
GUI mặc định mở `FrmMain` với menu bốn chức năng và tải Sản phẩm. Dùng ManualRunner để mở sản phẩm độc lập.
Không cần MySQL để build hoặc mở Form khung; cần MySQL khi chạy truy vấn/migration.

### Kiểm thử nền tảng

Chỉ chạy các test cấu hình không cần database:

```powershell
dotnet test tests/QuanLyKhoHang.DAL.Tests --configuration Release --filter Category=Unit
```

Để chạy toàn bộ test, dùng MySQL kiểm thử riêng. Thiết lập
`QUANLYKHO_TEST_CONNECTION_STRING` bằng tài khoản được phép tạo/xóa database
kiểm thử. Ví dụ PowerShell, thay các giá trị mẫu bằng tài khoản cục bộ:

```powershell
$env:QUANLYKHO_TEST_CONNECTION_STRING = 'Server=127.0.0.1;Port=3306;Database=QuanLyKhoHang_Test;User ID=YOUR_TEST_USER;Password=YOUR_TEST_PASSWORD;'
dotnet test tests/QuanLyKhoHang.DAL.Tests --configuration Release
```

macOS/Linux dùng `export QUANLYKHO_TEST_CONNECTION_STRING='...'` với cùng định dạng.
Fixture tự thay tên database thành `QuanLyKhoHang_Test_<Guid>`, áp dụng migration
và xóa database ngẫu nhiên đó khi xong; không xóa database ghi trong chuỗi đầu vào.
Các test kiểm tra schema, áp dụng migration lặp, Unicode/decimal/mặc định dữ liệu,
khóa ngoại, CHECK và rollback giao dịch. Đây là kiểm thử nền tảng; chưa nghiệm thu
nghiệp vụ DAO/BUS/Form nhập/xuất. Bộ test cũng đã có CRUD, tìm/lọc và các quy tắc sản phẩm. Nếu không cấu hình MySQL, các integration test báo
lỗi rõ ràng, không được tự bỏ qua và ghi là đạt.

## 5. Kiểm tra trước khi bàn giao

- `dotnet restore QuanLyKhoHang.sln` và `dotnet build QuanLyKhoHang.sln --no-restore` thành công.
- Trên Windows, mở được Form của phần mình và thử các thao tác thực tế.
- Hoàn thành các ca kiểm thử liên quan trong [kiểm thử tích hợp](kiem-thu-tich-hop.md).
- Ghi kết quả thật vào Pull Request; phân biệt phần đã kiểm tra và phần còn chờ tích hợp.
