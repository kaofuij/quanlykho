# Quản lý kho hàng

Khung đồ án C# Windows Forms theo kiến trúc bốn tầng, chia công việc cho bốn
thành viên. Mục tiêu của lần khởi tạo này là giúp cả nhóm clone về và bắt đầu
đúng phần được giao.

**Trạng thái:** nền tảng MySQL và chức năng sản phẩm đã được triển khai: CRUD,
tìm kiếm/lọc, xóa hoặc ngừng kinh doanh theo lịch sử, bảo vệ tồn khi cập nhật.
Từ `FrmMain` có thể mở Sản phẩm và [Nhập kho](docs/huong-dan-nhap-kho.md).
Xuất kho và thống kê vẫn đang chờ tích hợp.
Thành viên 1 chạy `QuanLyKhoHang.GUI.ManualRunner` để dùng Form sản phẩm độc lập:
[xem hướng dẫn chạy sản phẩm](docs/huong-dan-san-pham.md).

## Bắt đầu

1. Cài Windows, Visual Studio 2026 với workload **.NET desktop development**
   và .NET SDK 10 ổn định. Dùng MySQL 8.4 cho giai đoạn dữ liệu.
2. Clone và build:

   ```powershell
   git clone https://github.com/kaofuij/quanlykho.git
   cd quanlykho
   dotnet restore QuanLyKhoHang.sln
   dotnet build QuanLyKhoHang.sln --no-restore
   ```

3. Mở `QuanLyKhoHang.sln`; TV1 chọn `QuanLyKhoHang.GUI.ManualRunner` làm Startup
   Project và cấu hình MySQL/migration theo hướng dẫn sản phẩm. GUI mặc định vẫn mở `FrmMain` của TV4.
4. Đọc file phân công của mình rồi tạo nhánh theo [quy trình Git](docs/quy-trinh-git.md).

Hướng dẫn đầy đủ và giới hạn trên macOS/Linux:
[Cài đặt và chạy](docs/huong-dan-cai-dat.md).

## Cấu trúc

```text
QuanLyKhoHang.sln
src/
├── QuanLyKhoHang.GUI/          # Windows Forms; chỉ gọi BUS
│   ├── Forms/                 # FrmMain + 4 Form chức năng, kèm Designer
│   ├── Program.cs
│   └── App.config             # Không dùng để nạp connection string
├── QuanLyKhoHang.BUS/          # Nghiệp vụ sản phẩm, nhập kho và đăng ký DI
├── QuanLyKhoHang.DAL/          # Context/factory, mapping, migration và các DAO
└── QuanLyKhoHang.Entity/       # Năm Entity + DTO BaoCao
tests/QuanLyKhoHang.DAL.Tests/  # Test cấu hình, nghiệp vụ và tích hợp MySQL
tests/QuanLyKhoHang.GUI.ManualRunner/ # Chạy FrmSanPham; smoke test riêng trên Windows
.config/dotnet-tools.json       # Pin phiên bản dotnet-ef
docs/
├── Phan_cong_project_Quan_ly_kho_hang.md  # Tài liệu gốc, giữ nguyên nội dung
├── huong-dan-cai-dat.md
├── huong-dan-san-pham.md
├── kien-truc-va-database.md
├── hop-dong-phuong-thuc.md
├── quy-trinh-git.md
├── kiem-thu-tich-hop.md
├── ke-hoach-khoi-tao.md
└── phan-cong/                  # Yêu cầu và checklist của từng thành viên
```

## Nhận việc

| Thành viên | Phần phụ trách | Nhánh | Tài liệu |
| --- | --- | --- | --- |
| 1 | Sản phẩm, EF Core, DbContext, Migration | `feature/san-pham` | [Yêu cầu TV1](docs/phan-cong/thanh-vien-1-san-pham.md) |
| 2 | Nhập kho | `feature/nhap-kho` | [Yêu cầu TV2](docs/phan-cong/thanh-vien-2-nhap-kho.md) |
| 3 | Xuất kho | `feature/xuat-kho` | [Yêu cầu TV3](docs/phan-cong/thanh-vien-3-xuat-kho.md) |
| 4 | Thống kê, báo cáo, FrmMain | `feature/thong-ke` | [Yêu cầu TV4](docs/phan-cong/thanh-vien-4-thong-ke.md) |

Tên người thực hiện dùng số thứ tự theo tài liệu gốc; nhóm tự đối chiếu với
danh sách thành viên thực tế.

## Thứ tự phối hợp

1. Cả nhóm duyệt [kiến trúc/database](docs/kien-truc-va-database.md) và
   [hợp đồng phương thức](docs/hop-dong-phuong-thuc.md).
2. Nền tảng đã khai báo cả năm Entity theo schema thống nhất. TV2/TV3 nhận các
   Entity này để triển khai nghiệp vụ; không tạo lại Entity hoặc migration riêng.
3. Các thành viên làm giao diện, BUS và DAO trên nhánh riêng, sử dụng context/factory
   dùng chung. Cấu hình MySQL và áp dụng migration theo hướng dẫn cài đặt.
4. Cập nhật nền tảng từ `main`, hoàn thành chức năng và tạo Pull Request.
5. TV4 tích hợp điều hướng; cả nhóm chạy [kịch bản kiểm thử](docs/kiem-thu-tich-hop.md).

## Tài liệu gốc và quy ước

[Phân tích và phân công ban đầu](docs/Phan_cong_project_Quan_ly_kho_hang.md)
được chuyển vào `docs/` và giữ nguyên nội dung. Các tài liệu mới cụ thể hóa
cách triển khai; khi cần đổi nghiệp vụ, cả nhóm thống nhất và cập nhật tài liệu
cùng Pull Request. Không tự thay schema, package dùng chung hoặc hợp đồng gọi hàm.

Không commit mật khẩu MySQL. Không sửa trực tiếp tồn kho ở Form sản phẩm.
Nhập/xuất phải lưu phiếu, chi tiết và cập nhật tồn trong cùng transaction.
