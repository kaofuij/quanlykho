# Chạy và sử dụng chức năng sản phẩm — thành viên 1

Phần sản phẩm có đủ Entity/mapping, DAO, BUS và `FrmSanPham`. Chương trình chạy
riêng giúp kiểm tra chức năng này trước khi TV4 tích hợp điều hướng ở `FrmMain`.
Chế độ chạy bình thường dùng MySQL thật; dữ liệu minh họa chỉ xuất hiện khi
chạy tham số `--smoke-test` phục vụ kiểm thử tự động.

## 1. Chuẩn bị trên máy Windows

Cài .NET SDK 10 và MySQL 8.4. Nếu dùng Visual Studio, cài workload desktop theo
[hướng dẫn cài đặt](huong-dan-cai-dat.md).

Trong lúc PR chưa ghép vào `main`, lấy đúng nhánh:

```powershell
git clone --branch feature/san-pham https://github.com/kaofuij/quanlykho.git
cd quanlykho
```

Nếu đã clone, commit/cất thay đổi của mình trước khi chuyển nhánh rồi chạy:

```powershell
git fetch origin
git switch feature/san-pham
git pull --ff-only origin feature/san-pham
```

Cấu hình tài khoản MySQL của máy Windows trong cùng PowerShell. Các giá trị
`YOUR_USER`/`YOUR_PASSWORD` dưới đây là mẫu cần thay, không phải tài khoản có sẵn:

```powershell
$env:QUANLYKHO_CONNECTION_STRING = 'Server=127.0.0.1;Port=3306;Database=QuanLyKhoHang;User ID=YOUR_USER;Password=YOUR_PASSWORD;'
dotnet tool restore
dotnet restore QuanLyKhoHang.sln
dotnet build QuanLyKhoHang.sln --configuration Release --no-restore
dotnet ef database update --project src/QuanLyKhoHang.DAL --startup-project src/QuanLyKhoHang.DAL --configuration Release --no-build
dotnet run --project tests/QuanLyKhoHang.GUI.ManualRunner --configuration Release --no-build
```

Trong Visual Studio, có thể chọn `QuanLyKhoHang.GUI.ManualRunner` làm Startup
Project rồi F5. IDE phải nhận được biến môi trường kết nối. `GUI/Program.cs`
vẫn mở `FrmMain` theo phần việc TV4, nên chọn GUI làm startup hiện chưa có menu
sản phẩm. Không sửa `Program.cs` chỉ để thử Form của mình.

## 2. Thao tác trên Form

| Thao tác | Cách dùng |
| --- | --- |
| Thêm | Bấm **Nhập mới**, điền tên và giá, chọn/nhập danh mục và đơn vị; bấm **Thêm sản phẩm** |
| Sửa | Chọn một dòng trong bảng, sửa thông tin rồi bấm **Lưu thay đổi** |
| Xóa/ngừng | Chọn dòng, bấm **Xóa / ngừng kinh doanh** và xác nhận; hệ thống quyết định theo lịch sử thực tế |
| Tìm/lọc | Nhập mã/tên, chọn danh mục/trạng thái và bấm **Tìm / lọc**; có thể dùng đồng thời cả ba điều kiện |
| Làm mới | Tải lại danh sách, bỏ bộ lọc và đưa Form về trạng thái thêm mới |

- Giá theo định dạng Việt Nam: `125.000,50` hoặc `125000,50`; dấu phẩy là phần lẻ.
- Không nhận nhóm số sai như `12.34`, giá âm, giá quá `9.999.999.999.999,99`
  hoặc quá hai chữ số thập phân.
- Tên bắt buộc, tối đa 150 ký tự; danh mục 100, đơn vị 30. Khoảng trắng đầu/cuối được bỏ.
- Mã và tồn chỉ đọc. Thêm mới luôn tồn 0; sửa thông tin không ghi đè tồn hiện tại.
- Sản phẩm chưa có giao dịch được xóa. Có lịch sử nhập hoặc xuất thì ngừng kinh doanh;
  lịch sử được giữ nguyên. Có thể bật lại trạng thái qua sửa thông tin nếu cần.
- Form khóa thao tác trong lúc xử lý để ngăn lưu lặp. Nếu server đã lưu nhưng
  tải lại danh sách thất bại, Form giữ mã đã lưu và yêu cầu làm mới, không cho thêm lại.
- Thiếu cấu hình được thông báo rõ; lỗi kỹ thuật không hiển thị connection string/mật khẩu.

## 3. API cho các thành viên khác

`new SanPhamBUS()` dùng cấu hình chung khi có thao tác. TV2/TV3 dùng `GetAll`,
`GetById`, `LocSanPham` để chọn sản phẩm đang kinh doanh và đọc tồn hiện tại.
Lịch sử/báo cáo vẫn đọc được hàng ngừng kinh doanh.

API cũ giữ nguyên. Có thêm overload tìm kiếm kết hợp danh mục/trạng thái trong
[hợp đồng phương thức](hop-dong-phuong-thuc.md). Hai interface `ISanPhamDAO`
và `ISanPhamBUS` cho phép kiểm thử/inject phụ thuộc; không thêm tầng kiến trúc mới.

TV4 mở Form từ màn hình chính bằng `new FrmSanPham()`; có thể dùng `Show` hoặc
`ShowDialog` theo quy ước điều hướng của nhóm. Form chỉ gọi BUS, không gọi DAO.

Xóa sản phẩm dùng transaction `ReadCommitted` và khóa dòng `FOR UPDATE` trước
khi kiểm tra lịch sử. TV2/TV3 vẫn phải triển khai transaction lưu phiếu/chi tiết/tồn,
kiểm tra lại trạng thái/tồn và tuân thủ thứ tự khóa sản phẩm theo mã tăng dần.

## 4. Kiểm thử và bản chạy Windows

Chỉ chạy test không cần MySQL:

```powershell
dotnet test tests/QuanLyKhoHang.DAL.Tests --configuration Release --filter Category=Unit
```

Toàn bộ test cần `QUANLYKHO_TEST_CONNECTION_STRING` tới MySQL kiểm thử riêng
với quyền tạo/xóa database ngẫu nhiên, theo [hướng dẫn nền tảng](huong-dan-cai-dat.md).

```powershell
dotnet test tests/QuanLyKhoHang.DAL.Tests --configuration Release
```

Trên Windows có thể tự chạy smoke test giao diện và xuất ảnh:

```powershell
dotnet run --project tests/QuanLyKhoHang.GUI.ManualRunner --configuration Release -- --smoke-test --output-directory artifacts/ui-preview
```

Chế độ này dùng BUS thật với DAO bộ nhớ để kiểm tra hành vi Form, không cần
MySQL và không phải bằng chứng truy cập database. Bộ integration test phía trên
kiểm tra BUS/DAO với MySQL thật. Workflow **San pham Windows** thực hiện build,
unit test, smoke test native Windows và tạo các artifact:

- `san-pham-ui-preview`: ảnh Form và `smoke-result.json`.
- `san-pham-win-x64`: ứng dụng kèm .NET runtime cho Windows x64.

Mở tab Actions trên GitHub, chọn lần chạy thành công để tải artifact. Bản ứng dụng
vẫn cần MySQL được dựng bằng migration và biến môi trường kết nối. Nó không tự
chứa database hoặc tài khoản của máy phát triển.

Nếu tự xuất bản:

```powershell
dotnet publish tests/QuanLyKhoHang.GUI.ManualRunner --configuration Release --runtime win-x64 --self-contained true --output artifacts/san-pham-win-x64
```

Các Form/DAO/BUS nhập, xuất, thống kê và tích hợp `FrmMain` vẫn thuộc thành viên
2, 3, 4. Hoàn thành sản phẩm không đồng nghĩa hoàn thành toàn bộ đồ án.

## 5. Kết quả đã xác minh

Ngày 20/12/2026: 55/55 test nền tảng/BUS/DAO đạt trên MySQL 8.4.13; build Release
0 lỗi, 0 cảnh báo. [Windows run đã thành công](https://github.com/kaofuij/quanlykho/actions/runs/50544301639)
đã build, chạy 26 unit test, thực hiện 8 nhóm smoke test native Windows, xuất
ảnh ở kích thước thường/nhỏ và tạo ứng dụng Windows x64. Mã ứng dụng được kiểm
tra tại commit `a885b10`; các cập nhật tài liệu sau đó không đổi mã chức năng.

Việc dùng thử trên máy Windows cá nhân và tích hợp vào FrmMain chưa được thực
hiện thay người dùng/TV4. Phần lập trình và kiểm thử độc lập của TV1 đã hoàn thành.
