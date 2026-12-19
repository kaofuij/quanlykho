# Hợp đồng phương thức cần triển khai

Các chữ ký dưới đây là đề xuất cụ thể hóa tài liệu gốc để các thành viên
phối hợp. **Chưa có các phương thức này trong mã nguồn**; lớp hiện tại là khung
rỗng. Cả nhóm rà soát trước khi gọi chéo hoặc đổi hợp đồng.

Quy ước chung: API public của BUS/DAO là instance method; giai đoạn đầu dùng
đồng bộ. Mã tạo mới trả về khóa sau khi lưu thành công; truy vấn một mã không
tồn tại trả `null`, truy vấn danh sách trả list rỗng. Thao tác sửa/xóa mã không
tồn tại báo lỗi, không im lặng thành công. DAO materialize dữ liệu trước khi
dispose context; không trả `IQueryable` cho GUI/BUS.

## 1. Sản phẩm — TV1

```csharp
// SanPhamDAO
List<SanPham> GetAll();
SanPham? GetById(int maSP);
int Insert(SanPham sp);
void Update(SanPham sp);
void Delete(int maSP);
List<SanPham> Search(string keyword);
List<SanPham> Filter(string? danhMuc, bool? trangThai);

// SanPhamBUS
List<SanPham> GetAll();
SanPham? GetById(int maSP);
int ThemSanPham(SanPham sp);
void SuaSanPham(SanPham sp);
void XoaSanPham(int maSP);
List<SanPham> TimKiemSanPham(string keyword);
List<SanPham> LocSanPham(string? danhMuc, bool? trangThai);
```

Từ khóa rỗng trả toàn bộ; tìm theo tên hoặc mã nếu từ khóa là số nguyên.
`null` ở một bộ lọc nghĩa là không lọc tiêu chí đó. `Delete` thực hiện quy tắc
xóa hoặc ngừng kinh doanh tại thời điểm lưu, không làm mất lịch sử. Khi mở phiếu,
TV2/TV3 lấy sản phẩm đang kinh doanh và đọc tồn hiện tại, không tự sửa tồn qua API này.

## 2. Nhập kho — TV2

```csharp
// NhapKhoDAO
List<NhapKho> GetAll();
NhapKho? GetById(int maNhap);
List<ChiTietNhap> GetDetails(int maNhap);
int InsertReceipt(NhapKho nhap);

// NhapKhoBUS
List<NhapKho> GetAll();
NhapKho? GetById(int maNhap);
int TaoPhieuNhap(NhapKho nhap);
decimal TinhTongTien(NhapKho nhap);
List<ChiTietNhap> GetChiTietNhap(int maNhap);
```

Phiếu đầu vào chứa `ChiTietNhaps`; DAO lưu phiếu/chi tiết/tăng tồn nguyên tử.
`TinhTongTien` chỉ tính từ các dòng đang có, không ghi database.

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
