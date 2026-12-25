# Hợp đồng phương thức cần triển khai

Các chữ ký dưới đây là đề xuất cụ thể hóa tài liệu gốc để các thành viên
phối hợp. **API sản phẩm và nhập kho đã được triển khai**; API xuất/thống kê vẫn là hợp
đồng cho các thành viên phụ trách. Khi thay đổi chữ ký phải cập nhật tài liệu này.

API public của BUS/DAO là instance method. Nhập kho dùng Task cho thao tác với MySQL.
Mã tạo mới trả về khóa sau khi lưu thành công; truy vấn một mã không
tồn tại trả `null`, truy vấn danh sách trả list rỗng. Thao tác sửa/xóa mã không
tồn tại báo lỗi, không im lặng thành công. DAO materialize dữ liệu trước khi
dispose context; không trả `IQueryable` cho GUI/BUS.

## 1. Sản phẩm — TV1

```csharp
// SanPhamDAO
Task<List<SanPham>> GetActiveAsync();
List<SanPham> GetAll();
SanPham? GetById(int maSP);
int Insert(SanPham sp);
void Update(SanPham sp);
void Delete(int maSP);
List<SanPham> Search(string keyword);
List<SanPham> Search(string keyword, string? danhMuc, bool? trangThai);
List<SanPham> Filter(string? danhMuc, bool? trangThai);

// SanPhamBUS
Task<List<SanPham>> LayDangKinhDoanhAsync();
List<SanPham> GetAll();
SanPham? GetById(int maSP);
int ThemSanPham(SanPham sp);
void SuaSanPham(SanPham sp);
void XoaSanPham(int maSP);
List<SanPham> TimKiemSanPham(string keyword);
List<SanPham> TimKiemSanPham(string keyword, string? danhMuc, bool? trangThai);
List<SanPham> LocSanPham(string? danhMuc, bool? trangThai);
```

API sản phẩm triển khai qua `ISanPhamDAO` và `ISanPhamBUS`; constructor mặc định
dùng cấu hình môi trường khi có thao tác, constructor nhận interface/factory
cho phép kiểm thử và tích hợp.

Từ khóa rỗng trả toàn bộ; tìm theo tên hoặc mã nếu từ khóa là số nguyên.
`null` ở một bộ lọc nghĩa là không lọc tiêu chí đó. Overload ba tham số kết hợp
từ khóa, danh mục và trạng thái trong cùng truy vấn; các chữ ký cũ vẫn giữ nguyên. `Delete` thực hiện quy tắc
xóa hoặc ngừng kinh doanh tại thời điểm lưu, không làm mất lịch sử. Khi mở phiếu,
TV2/TV3 lấy sản phẩm đang kinh doanh và đọc tồn hiện tại, không tự sửa tồn qua API này.

## 2. Nhập kho — TV2

```csharp
// NhapKhoDAO
Task<List<NhapKho>> GetAllAsync();
Task<List<NhapKho>> GetByDateAsync(DateTime tuNgay, DateTime truocNgay);
Task<NhapKho?> GetByIdAsync(int maNhap);
Task<List<ChiTietNhap>> GetDetailsAsync(int maNhap);
Task<int> InsertReceiptAsync(NhapKho nhap);

// NhapKhoBUS
Task<List<NhapKho>> GetAllAsync();
Task<List<NhapKho>> LocTheoNgayAsync(DateTime tuNgay, DateTime denNgay);
Task<NhapKho?> GetByIdAsync(int maNhap);
Task<int> TaoPhieuNhapAsync(NhapKho nhap);
void KiemTraDong(ChiTietNhap dong);
decimal TinhTongTien(NhapKho nhap);
Task<List<ChiTietNhap>> GetChiTietNhapAsync(int maNhap);
```

Phiếu đầu vào chứa `ChiTietNhaps`; DAO lưu phiếu/chi tiết/tăng tồn nguyên tử.
`TinhTongTien` chỉ tính từ các dòng đang có, không ghi database.
Danh sách và bộ lọc trả về thông tin đầu phiếu. Dùng `GetByIdAsync` để lấy cả
chi tiết và sản phẩm. `LocTheoNgayAsync` lấy trọn cả ngày cuối, DAO nhận mốc
loại trừ là 0 giờ ngày kế tiếp. Xem [hướng dẫn nhập kho](huong-dan-nhap-kho.md).

## 3. Xuất kho — TV3

```csharp
// XuatKhoDAO
List<XuatKho> GetAll();
XuatKho? GetById(int maXuat);
List<ChiTietXuat> GetDetails(int maXuat);
int InsertReceipt(XuatKho xuat);

// XuatKhoBUS
List<XuatKho> GetAll();
XuatKho? GetById(int maXuat);
int TaoPhieuXuat(XuatKho xuat);
bool KiemTraTonKho(int maSP, int soLuong);
decimal TinhTongTien(XuatKho xuat);
List<ChiTietXuat> GetChiTietXuat(int maXuat);
```

Phiếu chứa `ChiTietXuats`. `KiemTraTonKho` hỗ trợ phản hồi ở GUI; kết quả này
không thay thế kiểm tra lại trong transaction ở `InsertReceipt`. Tổng hợp dòng
trùng sản phẩm trước khi kiểm tra tồn. `GetDetails` ở hai DAO trả rỗng khi không
có dữ liệu; dùng `GetById` khi cần phân biệt mã phiếu không tồn tại.

## 4. Thống kê — TV4

```csharp
// ThongKeDAO
int GetTongSanPham();
long GetTongTonKho();
int GetTongPhieuNhap(DateTime tuNgay, DateTime denNgay);
int GetTongPhieuXuat(DateTime tuNgay, DateTime denNgay);
List<SanPham> GetSanPhamSapHetHang();
BaoCao GetThongKeNhapXuat(DateTime tuNgay, DateTime denNgay);

// ThongKeBUS
BaoCao ThongKeTongQuan();
BaoCao ThongKeTheoThoiGian(DateTime tuNgay, DateTime denNgay);
List<SanPham> CanhBaoTonKho();
```

TV4 triển khai `BaoCao.cs` theo cấu trúc DTO thống nhất:

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `TongSanPham` | `int` | Số mã sản phẩm hiện tại |
| `TongTonKho` | `long` | Tổng tồn hiện tại |
| `TongPhieuNhap`, `TongPhieuXuat` | `int` | Số phiếu trong phạm vi báo cáo |
| `TongSoLuongNhap`, `TongSoLuongXuat` | `long` | Tổng lượng giao dịch |
| `TongGiaTriNhap`, `TongGiaTriXuat` | `decimal` | Tổng tiền tính từ chi tiết |
| `TheoNgay` | `List<NhapXuatTheoNgay>` | Dữ liệu biểu đồ |

DTO phụ `NhapXuatTheoNgay` có `DateTime Ngay`, `long SoLuongNhap`,
`long SoLuongXuat`, `decimal GiaTriNhap`, `decimal GiaTriXuat`; có thể đặt cùng
`BaoCao.cs`. Không mapping hai DTO thành bảng. DAO tổng hợp dữ liệu giao dịch;
BUS kết hợp tổng sản phẩm/tồn vào báo cáo. Tổng quan dùng toàn bộ lịch sử;
theo thời gian lọc gồm cả hai ngày đầu/cuối. Từ ngày lớn hơn đến ngày phải báo lỗi.

GUI chỉ gọi BUS, kể cả xem lịch sử. Đối chiếu [quy tắc nghiệp vụ](kien-truc-va-database.md)
để thống nhất xử lý lỗi và ý nghĩa bộ lọc.
