# Kịch bản kiểm thử và nghiệm thu

Đây là **danh sách cần chạy khi chức năng được triển khai**, chưa phải kết quả
kiểm thử. Khung rỗng chỉ kiểm tra build; không có nghiệp vụ để nghiệm thu lúc khởi tạo.
Khi tạo PR, ghi mã ca, dữ liệu, kết quả thực tế và bằng chứng.

## 1. Chuẩn bị

- Windows chạy được GUI, MySQL riêng phục vụ kiểm thử; không dùng database của người khác.
- Áp dụng migration đã ghép; chuẩn bị dữ liệu sạch hoặc dùng mã sản phẩm riêng cho từng ca.
- Ghi số lượng tồn/phiếu/chi tiết trước và sau, không chỉ dựa vào thông báo trên Form.
- Khi kiểm tra lỗi/rollback, dùng cách gây lỗi có kiểm soát trên database kiểm thử,
  không để mã gây lỗi trong bản bàn giao.

## 2. Ca kiểm thử theo chức năng

| Mã | Phụ trách | Thao tác | Kết quả cần đạt |
| --- | --- | --- | --- |
| NT-01 | TV1 | Restore và build solution | Bốn project build thành công |
| NT-02 | TV1 | Áp dụng migration trên schema mới | Đủ năm bảng, PK/FK, kiểu/độ dài/decimal đúng |
| NT-03 | TV1 | Thiếu hoặc sai cấu hình MySQL | Thông báo rõ, không lộ thông tin nhạy cảm |
| SP-01 | TV1 | Tạo sản phẩm hợp lệ | Mã tự tăng, tồn 0, trạng thái đang kinh doanh |
| SP-02 | TV1 | Tên rỗng/toàn khoảng trắng hoặc quá 150 ký tự | Từ chối; không ghi dữ liệu |
| SP-03 | TV1 | Giá nhập hoặc bán âm | Từ chối |
| SP-04 | TV1 | Tìm mã/tên và lọc danh mục/trạng thái | Danh sách đúng điều kiện, không dữ liệu thì rỗng |
| SP-05 | TV1 | Xóa sản phẩm chưa có giao dịch | Xóa được |
| SP-06 | TV1 | Xóa sản phẩm đã có giao dịch | Ngừng kinh doanh, lịch sử nguyên vẹn |
| SP-07 | TV1 | Sửa thông tin từ Form mở trước khi có giao dịch mới | Không ghi đè tồn mới bằng tồn cũ |
| NK-01 | TV2 | Tồn 20, nhập 15 | Tồn 35; có phiếu và đủ chi tiết |
| NK-02 | TV2 | Nhập nhiều sản phẩm, có dòng trùng mã | Tồn tăng đúng tổng; tiền đúng từng đơn giá |
| NK-03 | TV2 | Lưu phiếu rỗng, lượng 0/âm hoặc đơn giá âm | Từ chối, không thay database |
| NK-04 | TV2 | Mã sản phẩm sai hoặc sản phẩm đã ngừng kinh doanh | Từ chối khi lưu |
| NK-05 | TV2 | Gây lỗi sau một bước ghi trong transaction | Không còn phiếu/chi tiết dở dang; tồn không đổi |
| NK-06 | TV2 | Hai phiên cùng nhập 5 và 7 vào tồn 20 | Hai phiếu thành công, tồn cuối 32 |
| NK-07 | TV2 | Bấm lưu liên tục một phiếu | Không tạo lặp phiếu do thao tác UI |
| XK-01 | TV3 | Tồn 35, xuất 10 | Tồn 25, lịch sử đúng |
| XK-02 | TV3 | Tồn 35, xuất 40 | Từ chối; không lưu phiếu/chi tiết, tồn giữ 35 |
| XK-03 | TV3 | Tồn 10, hai dòng cùng mã: 6 và 5 | Từ chối tổng lượng 11 |
| XK-04 | TV3 | Tồn 10, xuất đúng 10 | Thành công, tồn 0 |
| XK-05 | TV3 | Phiếu rỗng, lượng 0/âm, giá âm hoặc mã sai | Từ chối, database không đổi |
| XK-06 | TV3 | Hai phiên cùng xuất 7 từ tồn 10 | Chỉ một phiếu thành công, tồn cuối 3 |
| XK-07 | TV3 | Tồn thay đổi sau lúc chọn sản phẩm, trước lúc lưu | Kiểm tra lại tồn khi lưu, không xuất vượt |
| XK-08 | TV3 | Gây lỗi giữa transaction | Rollback cả phiếu, chi tiết và tồn |
| TK-01 | TV4 | Chưa có sản phẩm/giao dịch | Tổng 0, danh sách/biểu đồ rỗng |
| TK-02 | TV4 | Có sản phẩm tồn 0, 1, 10, 11 | Cảnh báo đúng ngưỡng; 11 không thuộc danh sách cảnh báo |
| TK-03 | TV4 | Giao dịch ở đầu ngày đầu và cuối ngày cuối | Cả hai được tính; ngày ngoài khoảng bị loại |
| TK-04 | TV4 | Từ ngày lớn hơn đến ngày | Báo lỗi, không hiển thị dữ liệu sai |
| TK-05 | TV4 | Một phiếu có nhiều chi tiết | Đếm một phiếu, cộng đủ lượng/tiền |
| TK-06 | TV4 | Sửa giá tham khảo sản phẩm sau giao dịch | Giá trị báo cáo lịch sử không đổi |
| TK-07 | TV4 | Lọc ngày và xem sản phẩm ngừng kinh doanh | Tồn là hiện tại; lịch sử/cảnh báo vẫn đúng phạm vi |
| TH-01 | Cả nhóm | Mở đủ bốn Form từ FrmMain | Không lỗi điều hướng, đóng/mở lại được |
| TH-02 | Cả nhóm | Nhập/xuất rồi làm mới sản phẩm và thống kê | Các màn hình phản ánh dữ liệu mới |
| TH-03 | TV2/TV3 | Tồn 20, đồng thời nhập 5 và xuất 7 | Tồn cuối 18, không mất cập nhật |

## 3. Kịch bản demo chung

Tạo một sản phẩm mới, không dùng sản phẩm đã có lịch sử:

| Bước | Thao tác | Tồn mong đợi |
| --- | --- | --- |
| 1 | TV1 tạo sản phẩm A | 0 |
| 2 | TV2 nhập 100 A | 100 |
| 3 | TV3 xuất 30 A | 70 |
| 4 | TV4 mở thống kê và lịch sử | Tồn A bằng 70, nhập 100, xuất 30 |

Kiểm tra thêm: thử xuất 71 A bị từ chối; phiếu/chi tiết không tăng, tồn vẫn 70.

## 4. Ghi kết quả

Trong PR dùng bảng `Mã ca | Môi trường/dữ liệu | Kết quả thực tế | Đạt/chưa đạt`.
Đính kèm ảnh Form và truy vấn kiểm tra dữ liệu khi cần chứng minh transaction.
Ghi rõ ca chưa chạy và lý do; không dùng dữ liệu minh họa để kết luận MySQL hoạt động.

## 5. Kết quả kiểm tra nền tảng ngày 20/12/2026

Môi trường: macOS ARM64, .NET SDK 10.0.401, MySQL 8.4.13 trong môi trường kiểm
thử riêng. Đây là kết quả của tầng dữ liệu, chưa kiểm thử GUI hoặc nghiệp vụ các DAO.

- Build Release toàn solution: 0 lỗi, 0 cảnh báo.
- 28/28 test đạt, 0 test bị bỏ qua: 8 test cấu hình/factory và 20 integration test.
- Xác nhận năm bảng nghiệp vụ, áp dụng migration lặp không tạo trùng, mặc định
  tồn/trạng thái, giá decimal, Unicode/emoji và ghi rõ trạng thái `false`.
- Xác nhận FK từ chối mã sản phẩm sai, ngăn xóa cha có lịch sử, CHECK ngăn tồn/giá
  âm và số lượng chi tiết không dương; rollback khôi phục tồn và bỏ phiếu/chi tiết.
- Thử migration trên database tạo sẵn bằng latin1: kết quả chuyển thành utf8mb4,
  dữ liệu tiếng Việt/emoji lưu đọc đúng.
- Lỗi thiếu/sai định dạng connection string không đưa giá trị mật khẩu vào thông báo.

Các ca `SP`, `NK`, `XK`, `TK`, `TH` dành cho chức năng vẫn chờ triển khai/tích hợp;
không coi các test nền tảng này là nghiệm thu DAO/BUS/Form.

## 6. Kết quả phần sản phẩm ngày 20/12/2026

- 55/55 test đạt trên MySQL 8.4.13: 26 unit test và 29 integration test; không bỏ qua.
- Bao gồm các yêu cầu `SP-01..07`: thêm với tồn 0; từ chối tên rỗng/quá dài, giá
  âm/quá miền/quá hai chữ số lẻ và mã tự nhập; CRUD, tìm mã/tên, lọc kết hợp;
  xóa hàng chưa giao dịch, ngừng kinh doanh hàng có lịch sử; sửa dữ liệu cũ vẫn giữ tồn mới.
- Trường hợp giao dịch nhập đang khóa sản phẩm: thao tác xóa chờ commit rồi đọc
  lịch sử mới và ngừng kinh doanh, giữ đủ phiếu/chi tiết và tồn đã cập nhật.
- Native Windows smoke test kiểm tra Form, trường chỉ đọc, định dạng tiền Việt,
  CRUD, bộ lọc kết hợp, không có kết quả, xác nhận/hủy xóa, ngăn lưu lặp và xử lý lỗi.
- Smoke test dùng BUS thật/DAO bộ nhớ, xuất ảnh và báo cáo JSON; integration test
  kiểm tra DAO/BUS với MySQL thật. Hai nhóm có phạm vi riêng, không thay thế nhau.

Chưa dùng thử trên máy Windows cá nhân của người dùng hoặc kiểm thử điều hướng
`FrmMain`/nghiệp vụ nhập/xuất/thống kê của các thành viên khác. Các bước đó thuộc
nghiệm thu trên môi trường đích và tích hợp nhóm, không phải chức năng đã chạy.
