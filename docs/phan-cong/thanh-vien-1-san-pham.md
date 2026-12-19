# Thành viên 1 — Sản phẩm và nền tảng dữ liệu

**Nhánh:** `feature/san-pham`. Đọc [cài đặt](../huong-dan-cai-dat.md),
[kiến trúc/database](../kien-truc-va-database.md),
[hợp đồng phương thức](../hop-dong-phuong-thuc.md) trước khi triển khai.

## File phụ trách

- `src/QuanLyKhoHang.GUI/Forms/FrmSanPham.cs` và `.Designer.cs`/`.resx` nếu có.
- `src/QuanLyKhoHang.BUS/SanPhamBUS.cs`.
- `src/QuanLyKhoHang.DAL/SanPhamDAO.cs`.
- `src/QuanLyKhoHang.Entity/SanPham.cs`.
- Dùng chung: `AppDbContext.cs`, `DAL/Migrations/`, các `.csproj`, cấu hình
  MySQL/EF Core và công cụ migration. Thông báo nhóm khi sửa phần này.

Nền tảng dữ liệu đã được triển khai: năm Entity, EF Core/MySQL, context/factory,
mapping, migration và bộ kiểm thử. DAO/BUS/Form sản phẩm đã triển khai; chạy độc lập theo [hướng dẫn sản phẩm](../huong-dan-san-pham.md).

## A. Nền tảng dữ liệu đã triển khai

- [x] Khai báo năm Entity theo schema đã thống nhất; bổ sung Entity nhập/xuất theo phạm vi được giao thêm.
- [x] Hoàn thiện `SanPham`, navigation và quan hệ dữ liệu.
- [x] Pin EF Core 10.0.12, MySql.EntityFrameworkCore 10.0.12 và local tool cùng phiên bản.
- [x] Triển khai DbContext, DbSet, khóa, FK, giới hạn chuỗi và decimal.
- [x] Cấu hình `QUANLYKHO_CONNECTION_STRING`, kiểm tra lỗi định dạng và ghi hướng dẫn.
- [x] Bàn giao factory tạo context theo đơn vị công việc và quy ước transaction/khóa sản phẩm trong tài liệu.
- [x] Có design-time factory, chạy EF CLI bằng DAL mà không khởi động WinForms.
- [x] Tạo `InitialCreate` và model snapshot cho đầy đủ mô hình dùng chung.
- [x] Thử trên MySQL 8.4.13: 28/28 test đạt; EF CLI update hai lần và kiểm tra snapshot.
- [ ] Review và ghép PR nền tảng vào `main` để các thành viên cập nhật.

Nghiệp vụ và Form nhập/xuất vẫn do TV2/TV3 phụ trách. Quy ước khóa khi cập nhật tồn
cần được áp dụng trong DAO của họ và kiểm tra lại khi tích hợp, chưa phải nghiệp vụ đã làm.

## B. Chức năng sản phẩm

- Hiển thị danh sách; thêm, sửa; xóa sản phẩm chưa có giao dịch hoặc ngừng kinh doanh.
- Tìm theo mã/tên; lọc danh mục và trạng thái.
- Tên bắt buộc, giá không âm; kiểm tra độ dài theo schema.
- Mã tự tăng, tồn khởi tạo 0 và chỉ đọc trên Form. Sửa sản phẩm không ghi đè tồn.
- Không làm mất lịch sử nhập/xuất khi xóa/ngừng kinh doanh.

Control cần có theo tài liệu gốc: `txtMaSP`, `txtTenSP`, `cboDanhMuc`,
`cboDonViTinh`, `txtGiaNhap`, `txtGiaBan`, `txtTimKiem`, `dgvSanPham`,
`btnThem`, `btnSua`, `btnXoa`, `btnLamMoi`. Bổ sung bộ lọc danh mục/trạng thái
và hiển thị tồn chỉ đọc. GUI gọi BUS; không dùng context/DAO trong Form.

## C. Tiêu chí bàn giao

- [x] Entity SanPham và mapping hoàn chỉnh.
- [x] DAO và BUS theo hợp đồng đã thống nhất.
- [x] CRUD, tìm kiếm, lọc hoạt động trên MySQL thật.
- [x] Từ chối tên rỗng, tên quá dài, giá âm; mã không do người dùng nhập tùy ý.
- [x] Tạo mới luôn tồn 0; sửa thông tin không thay tồn sau giao dịch.
- [x] Có lịch sử thì ngừng kinh doanh, không xóa lịch sử.
- [x] Đã kiểm tra nhóm ca `SP` và nền tảng trong tài liệu kiểm thử.
- [x] Build thành công; có smoke test native Windows, ảnh Form và kết quả kiểm thử.
- [ ] Người dùng thử trên máy Windows cá nhân và nhóm review/ghép PR.
- [ ] TV4 ghép điều hướng `FrmMain` và nhóm chạy kiểm thử tích hợp các chức năng.

Nền tảng đã có Entity phiếu/chi tiết dùng chung để kiểm tra lịch sử. Cần phối hợp
TV2/TV3 về cách dùng transaction/khóa sản phẩm khi tích hợp nghiệp vụ. Không tự
sửa DAO/BUS/Form chức năng của thành viên khác để xử lý thiếu phần tích hợp.

## D. Kết quả phần sản phẩm

- 55/55 test nền tảng/BUS/DAO đạt trên MySQL 8.4.13: 26 unit và 29 integration test.
- Có kiểm tra xóa đồng thời với giao dịch mới, bảo toàn lịch sử và tồn kho.
- Workflow Windows chạy Form thật với BUS thật/DAO bộ nhớ để kiểm tra các thao tác
  giao diện, xuất ảnh và tạo bản Windows x64 kèm runtime. Đây là kiểm thử UI;
  dữ liệu MySQL thật được kiểm tra bởi bộ integration test riêng.
- Phần lập trình TV1 đã hoàn thành. Review/merge, dùng thử trên máy cá nhân và
  tích hợp vào các chức năng của nhóm vẫn cần thực hiện theo quy trình bàn giao.
