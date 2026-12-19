# Thành viên 4 — Thống kê, báo cáo và tích hợp GUI

**Nhánh:** `feature/thong-ke`. Đọc [kiến trúc/database](../kien-truc-va-database.md)
và [hợp đồng phương thức](../hop-dong-phuong-thuc.md) trước khi triển khai.

## File phụ trách

- `src/QuanLyKhoHang.GUI/Forms/FrmThongKe.cs`, `FrmMain.cs` và các file
  `.Designer.cs`/`.resx` tương ứng.
- `src/QuanLyKhoHang.BUS/ThongKeBUS.cs`.
- `src/QuanLyKhoHang.DAL/ThongKeDAO.cs`.
- `src/QuanLyKhoHang.Entity/BaoCao.cs` (DTO, không phải bảng).
- `GUI/Program.cs` khi cần điều chỉnh khởi động/tích hợp; trao đổi TV1 nếu liên quan cấu hình.

## A. Thống kê và báo cáo

1. Hiển thị tổng số mã sản phẩm, tổng tồn hiện tại và tổng số phiếu nhập/xuất.
2. Lọc ngày với `dtpTuNgay`, `dtpDenNgay`, `btnThongKe`; gồm cả ngày cuối.
   Từ ngày lớn hơn đến ngày phải báo lỗi.
3. Tổng số lượng/giá trị nhập xuất lấy từ chi tiết phiếu, không dùng giá hiện tại
   của sản phẩm để tính giao dịch lịch sử. Đếm phiếu không bị nhân theo số dòng.
4. Hiển thị biểu đồ nhập/xuất theo ngày: cả số lượng và giá trị.
   Thống nhất thư viện/giải pháp biểu đồ tương thích .NET 10 trước khi thêm package GUI.
5. Cảnh báo: tồn 0 hết hàng; 1–10 sắp hết; trên 10 bình thường.
   Danh sách gồm mã, tên, tồn và trạng thái kinh doanh; vẫn thấy hàng ngừng kinh doanh.
6. Xem lịch sử nhập/xuất và chi tiết qua BUS, không gọi DAO trực tiếp từ Form.
7. Không có dữ liệu thì hiển thị 0/danh sách rỗng, không phát sinh lỗi biểu đồ.
8. Bộ lọc ngày áp dụng cho giao dịch; tổng tồn và cảnh báo vẫn phản ánh hiện tại.

## B. FrmMain và tích hợp

- Tạo menu/nút mở bốn Form chức năng bằng đúng tên lớp hiện có.
- Thống nhất với các thành viên cách mở Form, làm mới dữ liệu và xử lý đóng/mở.
- Chỉ sửa Form của mình; không đổi tên control/sự kiện trong Form người khác.
- Phối hợp TV1 khi khởi tạo BUS/DAO và cấu hình dữ liệu được hoàn thiện.
- Sau nhập/xuất, mở/làm mới thống kê phải thấy tồn và tổng giao dịch mới.

## Phụ thuộc

TV1 cung cấp schema/context; TV2/TV3 cung cấp Entity và dữ liệu giao dịch.
Trong lúc chờ có thể triển khai Designer, DTO và điều hướng đến các Form rỗng.
Dữ liệu minh họa phải được thay bằng MySQL trước khi nghiệm thu.

## Tiêu chí bàn giao

- [ ] `BaoCao` và dữ liệu biểu đồ theo hợp đồng; không mapping DTO thành bảng.
- [ ] Tổng quan, lọc ngày, biểu đồ, cảnh báo và lịch sử hoạt động trên dữ liệu thật.
- [ ] Kiểm tra các ngưỡng tồn 0, 1, 10, 11.
- [ ] Lọc gồm giao dịch cuối ngày cuối; không đếm lặp phiếu nhiều chi tiết.
- [ ] Dữ liệu rỗng và khoảng ngày sai được xử lý rõ ràng.
- [ ] FrmMain mở đủ bốn Form; dữ liệu được làm mới sau giao dịch.
- [ ] Đã chạy các ca `TK`, `TH` và kịch bản demo tồn cuối 70.
- [ ] Build thành công, có ảnh Form/biểu đồ và kết quả kiểm thử trong PR.
