# Thành viên 3 — Xuất kho

**Nhánh:** `feature/xuat-kho`. Đọc [kiến trúc/database](../kien-truc-va-database.md)
và [hợp đồng phương thức](../hop-dong-phuong-thuc.md) trước khi triển khai.

## File phụ trách

- `src/QuanLyKhoHang.GUI/Forms/FrmXuatKho.cs` và `.Designer.cs`/`.resx` nếu có.
- `src/QuanLyKhoHang.BUS/XuatKhoBUS.cs`.
- `src/QuanLyKhoHang.DAL/XuatKhoDAO.cs`.
- `src/QuanLyKhoHang.Entity/XuatKho.cs`, `ChiTietXuat.cs`.

## Yêu cầu

1. Tiếp nhận và rà soát hai Entity xuất đã có trong nền tảng; sử dụng đúng tên trường/navigation.
   Nếu cần đổi schema, trao đổi TV1 để tạo migration mới, không tạo lại Entity.
2. Tạo phiếu có ngày xuất, ghi chú và nhiều dòng; hiển thị tồn hiện tại chỉ đọc.
3. Chọn sản phẩm đang kinh doanh; số lượng nguyên dương, đơn giá không âm.
4. Thêm/xóa dòng khi đang lập; tổng tiền tính từ giá và lượng trên từng dòng.
5. Kiểm tra tổng lượng xuất theo mã sản phẩm, kể cả khi có nhiều dòng cùng mã.
6. Khi lưu, kiểm tra lại tồn thực tế và trạng thái sản phẩm trong transaction;
   lưu phiếu, chi tiết và giảm tồn cùng một giao dịch.
7. Xử lý hai phiếu xuất đồng thời bằng cơ chế đã thống nhất với TV1: không tồn âm,
   không mất cập nhật. Kiểm tra ở Form/BUS trước khi lưu không đủ để bảo đảm điều này.
8. Nếu thiếu tồn hoặc bất kỳ bước nào lỗi, rollback toàn bộ và thông báo rõ.
9. Sau lưu: cập nhật tồn hiển thị và ngăn lưu lặp do bấm nút liên tục.
10. Xem danh sách phiếu/chi tiết từ MySQL. `Hủy` chỉ bỏ phiếu đang lập,
    chưa triển khai xóa/hủy phiếu đã lưu.

Control theo tài liệu gốc: `txtMaXuat`, `dtpNgayXuat`, `cboSanPham`,
`txtTonKho`, `txtSoLuongXuat`, `txtDonGia`, `dgvChiTietXuat`, `lblTongTien`,
`btnThemSP`, `btnXoaSP`, `btnLuuPhieu`, `btnHuy`. Bổ sung khu vực lịch sử/chi tiết.
Mã phiếu và tồn chỉ đọc. Form gọi BUS; dùng `SanPhamBUS` để lấy sản phẩm.

## Phụ thuộc và phối hợp

- Cần Entity `SanPham`, nền tảng EF/context và migration từ TV1.
- Trong lúc chờ: làm Designer, danh sách chi tiết và kiểm tra đầu vào.
- Không tự thêm context/migration hoặc sửa schema ngoài quy trình chung.
- Phối hợp TV2 về cập nhật tồn đồng thời; TV4 về dữ liệu lịch sử và báo cáo.

## Tiêu chí bàn giao

- [ ] Entity, DAO, BUS và Form theo hợp đồng.
- [ ] Tồn 35 xuất 10 còn 25; xuất 40 bị từ chối và giữ nguyên dữ liệu.
- [ ] Hai dòng cùng sản phẩm vượt tổng tồn bị từ chối.
- [ ] Tồn vừa đủ thì xuất thành công và tồn bằng 0.
- [ ] Từ chối phiếu rỗng, lượng ≤ 0, đơn giá âm và mã sản phẩm không hợp lệ.
- [ ] Lỗi sau khi ghi một phần không để lại phiếu/chi tiết hoặc tồn thay đổi.
- [ ] Hai phiên cùng xuất từ tồn 10, mỗi phiên 7: chỉ một phiên thành công, tồn cuối 3.
- [ ] Lịch sử hiển thị đúng đơn giá giao dịch.
- [ ] Đã chạy các ca `XK`, build thành công và ghi bằng chứng trong PR.
