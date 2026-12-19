# Kiến trúc và thiết kế database

Tài liệu thiết kế cho khung được duyệt ngày 19/12/2026. Chi tiết dưới đây là
quy ước triển khai của nhóm. Ngày 20/12/2026 đã bổ sung đầy đủ năm Entity,
mapping và migration `InitialCreate`; mỗi máy áp dụng migration lên MySQL riêng.
Tài liệu nguồn: [phân tích và phân công](Phan_cong_project_Quan_ly_kho_hang.md).

## 1. Bốn tầng

| Tầng | Tham chiếu trực tiếp | Trách nhiệm |
| --- | --- | --- |
| GUI | BUS, Entity | Hiển thị, lấy đầu vào, gọi BUS, thông báo lỗi dễ hiểu |
| BUS | DAL, Entity | Kiểm tra dữ liệu, nghiệp vụ, điều phối |
| DAL | Entity | EF Core/MySQL, truy vấn và transaction |
| Entity | Không có project nội bộ | Dữ liệu, quan hệ và DTO báo cáo |

Luồng: `Form → BUS → DAO → AppDbContext → MySQL`. GUI không gọi DAO hoặc tự
truy vấn database. `BaoCao` là DTO, không tạo DbSet/bảng cho DTO này.
Chỉ có một định nghĩa `AppDbContext`; mỗi thao tác có vòng đời context phù hợp.

Project references tuân theo bảng trên. Nền tảng DAL/Entity đã có mã;
DAO/BUS/Form sản phẩm đã có mã; các chức năng nhập/xuất/thống kê vẫn là khung.
Sản phẩm có thêm interface phục vụ inject/test và overload tìm kiếm kết hợp bộ lọc,
giữ nguyên API trước đó. Xem hướng dẫn sản phẩm và hợp đồng phương thức.

## 2. Mô hình dữ liệu cần triển khai

Khóa số nguyên tự tăng, chuỗi dùng Unicode (`utf8mb4` trên MySQL), giá dùng
`decimal(15,2)` và không âm. Các tên C# giữ đúng tên trong tài liệu gốc.

| Entity | Thuộc tính cần có |
| --- | --- |
| `SanPham` | `int MaSanPham`, `string TenSanPham` (bắt buộc, tối đa 150), `string? DanhMuc` (100), `string? DonViTinh` (30), `int SoLuongTon` (mặc định 0), `decimal GiaNhap`, `decimal GiaBan`, `bool TrangThai` (mặc định true) |
| `NhapKho` | `int MaNhap`, `DateTime NgayNhap`, `string? GhiChu` (255), `ICollection<ChiTietNhap> ChiTietNhaps` |
| `ChiTietNhap` | `int MaChiTietNhap`, `int MaNhap`, `int MaSanPham`, `int SoLuong`, `decimal DonGia`, navigation `NhapKho` và `SanPham` |
| `XuatKho` | `int MaXuat`, `DateTime NgayXuat`, `string? GhiChu` (255), `ICollection<ChiTietXuat> ChiTietXuats` |
| `ChiTietXuat` | `int MaChiTietXuat`, `int MaXuat`, `int MaSanPham`, `int SoLuong`, `decimal DonGia`, navigation `XuatKho` và `SanPham` |

`SanPham` có hai collection navigation `ChiTietNhaps`, `ChiTietXuats`. Các collection
khởi tạo rỗng, navigation bắt buộc được mapping đúng khóa ngoại.

- `NhapKho 1–n ChiTietNhap`, `SanPham 1–n ChiTietNhap`.
- `XuatKho 1–n ChiTietXuat`, `SanPham 1–n ChiTietXuat`.
- Không cascade delete từ sản phẩm xuống lịch sử; chỉ xóa sản phẩm chưa có giao dịch.
- Lịch sử phiếu đã lưu chỉ đọc trong phạm vi đồ án này. Hủy thao tác chỉ áp dụng
  cho phiếu đang lập, không tự phát sinh chức năng xóa/hủy phiếu đã lưu.
- Không đặt unique theo tên sản phẩm; khóa định danh là mã tự tăng.

Theo phạm vi được bổ sung ngày 20/12/2026, TV1 khai báo bốn Entity nhập/xuất
dùng chung theo schema này để hoàn thành nền tảng. DAO/BUS/Form nhập và xuất vẫn
do TV2/TV3 phụ trách. Thay đổi schema tiếp theo phải được thống nhất và tạo
migration mới qua TV1, không chỉnh lại migration đã được các máy áp dụng.

Tất cả bốn khóa ngoại từ chi tiết tới phiếu/sản phẩm dùng `RESTRICT`, không tự
xóa lịch sử theo đối tượng cha. Database có CHECK ngăn tồn/giá âm và lượng chi
tiết không dương. Việc phiếu phải có chi tiết, kiểm tra trạng thái sản phẩm,
chống xuất vượt tồn và cập nhật tồn trong transaction vẫn thuộc BUS/DAO;
không có trigger hoặc cơ chế tự tăng/giảm tồn khi chỉ thêm Entity chi tiết.

## 3. Quy tắc nghiệp vụ

### Sản phẩm

- Tên sau khi trim phải có nội dung và không vượt giới hạn; giá không âm.
- Tồn khởi tạo bằng 0. Form thêm/sửa sản phẩm không cho sửa tồn.
- `Update` chỉ sửa thông tin cho phép; không ghi đè tồn từ bản Entity cũ trên Form.
- Nếu chưa có giao dịch, có thể xóa; nếu có lịch sử thì chuyển `TrangThai = false`.
- Trạng thái sản phẩm ngừng kinh doanh vẫn xuất hiện khi xem lịch sử và báo cáo.
- Chỉ chọn sản phẩm đang kinh doanh cho phiếu mới. Nếu cần xuất thanh lý sản phẩm
  ngừng kinh doanh, nhóm phải bổ sung quy tắc riêng trước khi triển khai.

### Nhập/xuất

- Mỗi phiếu có ít nhất một dòng; số lượng nguyên dương, đơn giá không âm.
- Kiểm tra mã sản phẩm tồn tại và trạng thái tại thời điểm lưu.
- Gộp số lượng của các dòng cùng sản phẩm khi kiểm tra/cập nhật tồn. Nếu đơn giá
  khác nhau, có thể giữ nhiều dòng lịch sử nhưng vẫn tính tổng số lượng theo sản phẩm.
- Một transaction bao gồm phiếu, mọi chi tiết và cập nhật tồn. Lỗi bất kỳ bước nào
  thì rollback toàn bộ, không báo thành công và không để lại phiếu dở dang.
- Nhập phải tăng tồn từ dữ liệu hiện tại; xuất phải kiểm tra lại và giảm tồn trong
  cùng transaction. Tổng số lượng vượt miền `int` phải bị từ chối.
- TV1/TV2/TV3 thống nhất cơ chế khóa dòng hoặc cập nhật tồn có điều kiện để hai
  thao tác đồng thời không làm tồn âm hoặc mất cập nhật. Chỉ kiểm tra tồn ở BUS
  trước khi bắt đầu transaction là chưa đủ.
- Tổng tiền tính bằng `decimal`: tổng `SoLuong * DonGia` của các dòng; giá lịch sử
  lấy từ chi tiết phiếu, không lấy giá tham khảo hiện tại của sản phẩm.
- Dùng giờ địa phương thống nhất của nhóm cho `NgayNhap`/`NgayXuat`. Báo cáo theo
  ngày dùng khoảng `[tuNgay.Date, denNgay.Date.AddDays(1))` để gồm cả ngày cuối.

### Thống kê

- Tổng sản phẩm: đếm toàn bộ mã sản phẩm còn trong database, gồm sản phẩm ngừng kinh doanh.
- Tổng tồn hiện tại: tổng `SoLuongTon` của toàn bộ sản phẩm; không phụ thuộc bộ lọc ngày.
- Khoảng ngày chỉ lọc các phiếu, số lượng, giá trị nhập/xuất và biểu đồ giao dịch.
- Đếm phiếu theo mã phiếu, tránh đếm lặp khi join chi tiết.
- Ngưỡng ban đầu: tồn 0 = hết hàng; 1–10 = sắp hết; trên 10 = bình thường.
- Cảnh báo gồm mọi sản phẩm tồn ≤ 10, hiển thị cả trạng thái kinh doanh để phân biệt.
- Không có dữ liệu: số tổng bằng 0, danh sách/biểu đồ rỗng; không báo lỗi.

## 4. Hợp tác, lỗi và kiểm thử

Mỗi thành viên sửa nhóm file được giao. TV1 phụ trách schema/config/package;
TV4 phụ trách `FrmMain`. Thay hợp đồng phương thức cần cập nhật tài liệu và
các bên gọi trong cùng PR hoặc thống nhất thứ tự tích hợp.

Quy ước lỗi dự kiến: BUS từ chối đầu vào bằng `ArgumentException`, quy tắc tồn
kho/trạng thái bằng `InvalidOperationException`. DAL để lỗi kỹ thuật truyền lên
sau rollback; GUI bắt tại ranh giới thao tác, hiển thị thông báo phù hợp, không
hiển thị connection string/mật khẩu hoặc coi lỗi là kết quả rỗng/thành công.

Chạy [kiểm thử tích hợp](kiem-thu-tich-hop.md) trên MySQL thật và Windows sau khi
triển khai. Build khung chỉ xác nhận project references và cú pháp. Chưa tuyên bố
chức năng hoặc transaction đã hoạt động khi chưa có kết quả kiểm thử.
