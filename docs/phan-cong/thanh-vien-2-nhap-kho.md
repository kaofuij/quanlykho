# Thành viên 2 — Nhập kho

**Nhánh:** `feature/nhap-kho`. Đọc [kiến trúc/database](../kien-truc-va-database.md)
và [hợp đồng phương thức](../hop-dong-phuong-thuc.md) trước khi triển khai.

## File phụ trách

- `src/QuanLyKhoHang.GUI/Forms/FrmNhapKho.cs` và `.Designer.cs`/`.resx` nếu có.
- `src/QuanLyKhoHang.BUS/NhapKhoBUS.cs`.
- `src/QuanLyKhoHang.DAL/NhapKhoDAO.cs`.
- `src/QuanLyKhoHang.Entity/NhapKho.cs`, `ChiTietNhap.cs`.

## Yêu cầu

1. Tiếp nhận và rà soát hai Entity nhập đã có trong nền tảng; sử dụng đúng tên trường/navigation.
   Nếu cần đổi schema, trao đổi TV1 để tạo migration mới, không tạo lại Entity.
2. Tạo phiếu có ngày nhập, ghi chú và nhiều dòng sản phẩm.
3. Chọn sản phẩm đang kinh doanh; nhập số lượng nguyên dương và đơn giá không âm.
4. Thêm/xóa dòng trên phiếu đang lập; tính lại tổng tiền khi chi tiết thay đổi.
5. Không cho lưu phiếu rỗng, mã sản phẩm không tồn tại hoặc dữ liệu không hợp lệ.
6. Khi lưu, dùng một transaction để lưu phiếu, chi tiết và tăng tồn từ dữ liệu hiện tại.
   Mọi bước lỗi phải rollback. Không để hai phiếu nhập đồng thời làm mất cập nhật tồn.
7. Tổng hợp số lượng các dòng trùng mã để cập nhật tồn đúng; giữ giá từng dòng nếu khác nhau.
8. Sau thành công: làm mới dữ liệu và ngăn thao tác lưu lặp do người dùng bấm liên tục.
9. Xem danh sách phiếu và chi tiết lịch sử từ MySQL, gồm cả tên sản phẩm ngừng kinh doanh.
10. `Hủy` chỉ bỏ phiếu đang lập; không xóa hoặc hủy phiếu đã lưu trong phạm vi hiện tại.

Control theo tài liệu gốc: `txtMaNhap`, `dtpNgayNhap`, `cboSanPham`,
`txtSoLuong`, `txtDonGia`, `dgvChiTietNhap`, `lblTongTien`, `btnThemSP`,
`btnXoaSP`, `btnLuuPhieu`, `btnHuy`. Bổ sung khu vực xem lịch sử/chi tiết.
Mã phiếu chỉ đọc. Form chỉ gọi BUS, lấy danh sách sản phẩm qua `SanPhamBUS`.

## Phụ thuộc và phối hợp

- Cập nhật PR nền tảng sau khi ghép để nhận Entity, context/factory và migration của TV1.
- Trong lúc chờ: làm Designer, xử lý danh sách dòng đang lập và kiểm tra đầu vào.
- Không tự thêm context hoặc tạo migration. Đề xuất thay schema qua TV1.
- Phối hợp TV3 thống nhất cơ chế cập nhật tồn an toàn khi nhập/xuất đồng thời.
- Giữ chữ ký/hợp đồng dữ liệu để TV4 đọc được lịch sử nhập.

## Tiêu chí bàn giao

- [ ] Entity, DAO, BUS và Form hoàn chỉnh theo hợp đồng.
- [ ] Phiếu nhiều sản phẩm được lưu, tổng tiền lấy đúng số lượng và giá từng dòng.
- [ ] Tồn 20 nhập 15 thành 35; chi tiết trùng sản phẩm cộng đúng tổng lượng.
- [ ] Từ chối số lượng ≤ 0, đơn giá âm, phiếu rỗng và mã không hợp lệ.
- [ ] Lỗi giữa giao dịch không lưu phiếu/chi tiết hoặc cập nhật tồn một phần.
- [ ] Lịch sử lấy dữ liệu thật; giá lịch sử không đổi khi sửa giá sản phẩm.
- [ ] Đã chạy các ca `NK` và kiểm thử đồng thời liên quan.
- [ ] Build thành công, có ảnh Form và kết quả kiểm thử trong PR.
