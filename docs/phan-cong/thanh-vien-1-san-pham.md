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

Solution và bốn project đã được tạo. Các lớp hiện rỗng; phần ORM chưa được cài đặt.

## A. Nền tảng cần bàn giao sớm

- [ ] Thống nhất schema, tên navigation và hợp đồng phương thức với TV2/TV3/TV4.
- [ ] Hoàn thiện `SanPham`; phối hợp TV2/TV3 hoàn thiện bốn Entity phiếu/chi tiết.
- [ ] Chọn và pin EF Core 10/provider MySQL tương thích; ghi rõ phiên bản đã thử.
- [ ] Triển khai `AppDbContext`, DbSet, khóa, khóa ngoại, giới hạn chuỗi và decimal.
- [ ] Cấu hình kết nối cục bộ; không commit mật khẩu. Ghi cách cấu hình thực tế trong tài liệu cài đặt.
- [ ] Thống nhất vòng đời DAO/context và transaction với TV2/TV3.
- [ ] Thiết lập design-time factory và công cụ `dotnet-ef` phiên bản phù hợp.
- [ ] Chỉ tạo migration sau khi toàn bộ Entity đã thống nhất và ghép vào `main`.
- [ ] Thử tạo schema trên MySQL mới; commit migration/model snapshot, hướng dẫn áp dụng.
- [ ] Tạo PR nền tảng riêng để các thành viên cập nhật trước khi tích hợp DAO.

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

- [ ] Entity, DAO và BUS theo hợp đồng đã thống nhất.
- [ ] CRUD, tìm kiếm, lọc hoạt động trên MySQL thật.
- [ ] Từ chối tên rỗng, tên quá dài, giá âm; mã không do người dùng nhập tùy ý.
- [ ] Tạo mới luôn tồn 0; sửa thông tin không thay tồn sau giao dịch.
- [ ] Có lịch sử thì ngừng kinh doanh, không xóa lịch sử.
- [ ] Đã kiểm tra nhóm ca `SP` và nền tảng trong tài liệu kiểm thử.
- [ ] Build thành công, có ảnh Form và kết quả kiểm thử trong PR.

Phụ thuộc: Entity phiếu/chi tiết của TV2/TV3 để chốt mapping và kiểm tra lịch sử.
Không tự sửa file chức năng của thành viên khác để xử lý thiếu phần tích hợp.
