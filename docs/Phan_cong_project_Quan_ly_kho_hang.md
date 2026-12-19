# PHÂN TÍCH VÀ PHÂN CÔNG PROJECT QUẢN LÝ KHO HÀNG

## 1. Tổng quan dự án

**Tên dự án:** Phần mềm quản lý kho hàng\
**Công nghệ:** C# Windows Forms, MySQL, Entity Framework Code First,
Migration\
**Kiến trúc:** Four-Layer Architecture (kiến trúc 4 tầng)

### 1.1. Mục tiêu

Xây dựng phần mềm hỗ trợ quản lý hàng hóa trong kho, bao gồm quản lý
thông tin sản phẩm, nhập hàng, xuất hàng và thống kê tồn kho. Dữ liệu
được lưu trữ tập trung trên MySQL và truy cập thông qua Entity
Framework.

### 1.2. Bốn chức năng chính

  STT   Chức năng             Người phụ trách
  ----- --------------------- -----------------
  1     Quản lý sản phẩm      Thành viên 1
  2     Quản lý nhập kho      Thành viên 2
  3     Quản lý xuất kho      Thành viên 3
  4     Thống kê và báo cáo   Thành viên 4

## 2. Kiến trúc 4 tầng

Solution gồm bốn project:

``` text
QuanLyKhoHang
├── QuanLyKhoHang.GUI
├── QuanLyKhoHang.BUS
├── QuanLyKhoHang.DAL
└── QuanLyKhoHang.Entity
```

### 2.1. GUI -- Presentation Layer

Chịu trách nhiệm hiển thị giao diện, nhận thao tác người dùng và gọi các
lớp BUS.

``` text
QuanLyKhoHang.GUI
├── Forms
│   ├── FrmMain.cs
│   ├── FrmSanPham.cs
│   ├── FrmNhapKho.cs
│   ├── FrmXuatKho.cs
│   └── FrmThongKe.cs
├── Program.cs
└── App.config
```

### 2.2. BUS -- Business Logic Layer

Chịu trách nhiệm xử lý nghiệp vụ, kiểm tra dữ liệu đầu vào và điều phối
các thao tác thông qua DAL.

``` text
QuanLyKhoHang.BUS
├── SanPhamBUS.cs
├── NhapKhoBUS.cs
├── XuatKhoBUS.cs
└── ThongKeBUS.cs
```

### 2.3. DAL -- Data Access Layer

Chịu trách nhiệm truy cập MySQL thông qua Entity Framework Core.

``` text
QuanLyKhoHang.DAL
├── Migrations
├── AppDbContext.cs
├── SanPhamDAO.cs
├── NhapKhoDAO.cs
├── XuatKhoDAO.cs
└── ThongKeDAO.cs
```

Migration được quản lý tập trung tại project DAL. Nhóm thống nhất Entity
và cấu trúc database trước khi tạo Migration.

### 2.4. Entity -- Data Model Layer

Chứa các class đại diện cho dữ liệu của hệ thống.

``` text
QuanLyKhoHang.Entity
├── SanPham.cs
├── NhapKho.cs
├── ChiTietNhap.cs
├── XuatKho.cs
├── ChiTietXuat.cs
└── BaoCao.cs
```

`BaoCao.cs` là DTO/model dùng để truyền dữ liệu tổng hợp lên giao diện,
không nhất thiết tương ứng với một bảng trong database.

### 2.5. Project Reference

  Project   Project cần tham chiếu
  --------- -------------------------------------
  GUI       BUS, Entity
  BUS       DAL, Entity
  DAL       Entity
  Entity    Không tham chiếu project nội bộ nào

Luồng xử lý:

``` text
Người dùng
    |
    v
GUI (Windows Forms)
    |
    v
BUS (Xử lý nghiệp vụ)
    |
    v
DAL (Truy cập dữ liệu)
    |
    v
Entity Framework Core
    |
    v
MySQL
```

Không viết truy vấn database trực tiếp trong Form. GUI không gọi DAO
trực tiếp.

## 3. Phân tích cơ sở dữ liệu

Đề xuất năm bảng chính:

  Bảng          Mục đích
  ------------- -----------------------------------
  SanPham       Lưu thông tin sản phẩm
  NhapKho       Lưu thông tin phiếu nhập
  ChiTietNhap   Lưu các sản phẩm trong phiếu nhập
  XuatKho       Lưu thông tin phiếu xuất
  ChiTietXuat   Lưu các sản phẩm trong phiếu xuất

### 3.1. Các trường dữ liệu đề xuất

**SanPham**

  Trường       Kiểu dữ liệu gợi ý   Ghi chú
  ------------ -------------------- ----------------------------------
  MaSanPham    int                  Khóa chính, tự tăng
  TenSanPham   varchar(150)         Bắt buộc
  DanhMuc      varchar(100)         Danh mục sản phẩm
  DonViTinh    varchar(30)          Ví dụ: cái, hộp
  SoLuongTon   int                  Mặc định 0
  GiaNhap      decimal(15,2)        Giá nhập tham khảo
  GiaBan       decimal(15,2)        Giá bán tham khảo
  TrangThai    bool                 Đang kinh doanh/ngừng kinh doanh

**NhapKho**

  Trường     Kiểu dữ liệu gợi ý   Ghi chú
  ---------- -------------------- ---------------------
  MaNhap     int                  Khóa chính, tự tăng
  NgayNhap   datetime             Ngày lập phiếu
  GhiChu     varchar(255)         Không bắt buộc

**ChiTietNhap**

  Trường          Kiểu dữ liệu gợi ý   Ghi chú
  --------------- -------------------- --------------------------------------
  MaChiTietNhap   int                  Khóa chính
  MaNhap          int                  Khóa ngoại đến NhapKho
  MaSanPham       int                  Khóa ngoại đến SanPham
  SoLuong         int                  Phải lớn hơn 0
  DonGia          decimal(15,2)        Đơn giá nhập tại thời điểm giao dịch

**XuatKho**

  Trường     Kiểu dữ liệu gợi ý   Ghi chú
  ---------- -------------------- ---------------------
  MaXuat     int                  Khóa chính, tự tăng
  NgayXuat   datetime             Ngày lập phiếu
  GhiChu     varchar(255)         Không bắt buộc

**ChiTietXuat**

  Trường          Kiểu dữ liệu gợi ý   Ghi chú
  --------------- -------------------- --------------------------------------
  MaChiTietXuat   int                  Khóa chính
  MaXuat          int                  Khóa ngoại đến XuatKho
  MaSanPham       int                  Khóa ngoại đến SanPham
  SoLuong         int                  Phải lớn hơn 0
  DonGia          decimal(15,2)        Đơn giá xuất tại thời điểm giao dịch

### 3.2. Quan hệ giữa các bảng

-   Một phiếu nhập có nhiều chi tiết nhập.
-   Một sản phẩm có thể xuất hiện trong nhiều chi tiết nhập.
-   Một phiếu xuất có nhiều chi tiết xuất.
-   Một sản phẩm có thể xuất hiện trong nhiều chi tiết xuất.

``` text
SanPham 1 ----- n ChiTietNhap n ----- 1 NhapKho

SanPham 1 ----- n ChiTietXuat n ----- 1 XuatKho
```

### 3.3. Quy tắc dữ liệu chung

1.  Mỗi sản phẩm có mã duy nhất.
2.  Số lượng tồn ban đầu bằng 0.
3.  Nhập kho thành công thì tăng số lượng tồn.
4.  Xuất kho thành công thì giảm số lượng tồn.
5.  Không cho phép xuất vượt quá tồn kho.
6.  Số lượng nhập/xuất phải lớn hơn 0.
7.  Không nên xóa sản phẩm đã phát sinh giao dịch; nên chuyển trạng thái
    ngừng kinh doanh.
8.  Mỗi phiếu nhập/xuất phải có ít nhất một dòng chi tiết.
9.  Khi lưu phiếu, chi tiết phiếu và cập nhật tồn kho phải nằm trong
    cùng transaction.

**Lưu ý về dữ liệu tồn kho:** Không cho người dùng sửa trực tiếp
`SoLuongTon` trên màn hình sản phẩm. Việc thay đổi tồn kho phải thông
qua nghiệp vụ nhập hoặc xuất. Nếu cần chức năng kiểm kê/điều chỉnh kho,
nhóm nên phân tích và bổ sung riêng.

## 4. Phân công chi tiết cho bốn thành viên

## 4.1. Thành viên 1 -- Quản lý sản phẩm

**Mục tiêu:** Quản lý thông tin sản phẩm trong hệ thống.

### Chức năng

  -----------------------------------------------------------------------
  STT                     Chức năng               Mô tả
  ----------------------- ----------------------- -----------------------
  1                       Hiển thị                Hiển thị danh sách sản
                                                  phẩm

  2                       Thêm                    Thêm sản phẩm mới

  3                       Sửa                     Cập nhật thông tin sản
                                                  phẩm

  4                       Xóa/ngừng kinh doanh    Chỉ xóa khi chưa phát
                                                  sinh giao dịch; nếu đã
                                                  có lịch sử thì chuyển
                                                  trạng thái

  5                       Tìm kiếm                Tìm theo mã hoặc tên

  6                       Lọc                     Lọc theo danh mục/trạng
                                                  thái
  -----------------------------------------------------------------------

### Giao diện FrmSanPham

  Tên control    Loại           Chức năng
  -------------- -------------- ----------------------------------
  txtMaSP        TextBox        Mã sản phẩm, chỉ đọc nếu tự tăng
  txtTenSP       TextBox        Tên sản phẩm
  cboDanhMuc     ComboBox       Danh mục
  cboDonViTinh   ComboBox       Đơn vị tính
  txtGiaNhap     TextBox        Giá nhập tham khảo
  txtGiaBan      TextBox        Giá bán tham khảo
  txtTimKiem     TextBox        Từ khóa tìm kiếm
  dgvSanPham     DataGridView   Danh sách sản phẩm
  btnThem        Button         Thêm
  btnSua         Button         Cập nhật
  btnXoa         Button         Xóa/ngừng kinh doanh
  btnLamMoi      Button         Làm mới

`SoLuongTon` được hiển thị ở chế độ chỉ đọc.

### File phụ trách

``` text
GUI:    FrmSanPham.cs
BUS:    SanPhamBUS.cs
DAL:    SanPhamDAO.cs
Entity: SanPham.cs
```

### Phương thức đề xuất

**SanPhamDAO.cs**

``` csharp
GetAll()
GetById(int maSP)
Insert(SanPham sp)
Update(SanPham sp)
Delete(int maSP)
Search(string keyword)
```

**SanPhamBUS.cs**

``` csharp
GetAll()
ThemSanPham(SanPham sp)
SuaSanPham(SanPham sp)
XoaSanPham(int maSP)
TimKiemSanPham(string keyword)
```

BUS cần kiểm tra tên sản phẩm không rỗng, giá không âm, dữ liệu hợp lệ
và quy tắc xóa sản phẩm.

**Sản phẩm bàn giao:** Form quản lý sản phẩm hoàn chỉnh, CRUD, tìm kiếm
và lọc hoạt động với MySQL.

## 4.2. Thành viên 2 -- Quản lý nhập kho

**Mục tiêu:** Lập phiếu nhập, lưu chi tiết nhập và cập nhật tồn kho.

### Chức năng

  STT   Chức năng        Mô tả
  ----- ---------------- --------------------------------------
  1     Tạo phiếu nhập   Tạo phiếu mới
  2     Chọn sản phẩm    Chọn từ danh sách sản phẩm
  3     Nhập số lượng    Nhập số lượng hàng
  4     Nhập đơn giá     Nhập đơn giá tại thời điểm nhập
  5     Thêm chi tiết    Thêm sản phẩm vào danh sách phiếu
  6     Lưu phiếu        Lưu phiếu và chi tiết nhập
  7     Xem lịch sử      Xem danh sách phiếu nhập và chi tiết

### Giao diện FrmNhapKho

  Tên control      Loại             Chức năng
  ---------------- ---------------- ---------------------------------------
  txtMaNhap        TextBox          Mã phiếu nhập, có thể tự tăng
  dtpNgayNhap      DateTimePicker   Ngày nhập
  cboSanPham       ComboBox         Chọn sản phẩm
  txtSoLuong       TextBox          Số lượng nhập
  txtDonGia        TextBox          Đơn giá nhập
  dgvChiTietNhap   DataGridView     Danh sách chi tiết
  lblTongTien      Label            Tổng tiền phiếu
  btnThemSP        Button           Thêm dòng chi tiết
  btnXoaSP         Button           Xóa dòng chi tiết khỏi phiếu đang lập
  btnLuuPhieu      Button           Lưu phiếu
  btnHuy           Button           Hủy thao tác

### File phụ trách

``` text
GUI:    FrmNhapKho.cs
BUS:    NhapKhoBUS.cs
DAL:    NhapKhoDAO.cs
Entity: NhapKho.cs, ChiTietNhap.cs
```

### Phương thức đề xuất

**NhapKhoDAO.cs**

``` csharp
GetAll()
GetById(int maNhap)
GetDetails(int maNhap)
InsertReceipt(NhapKho nhap)
```

**NhapKhoBUS.cs**

``` csharp
GetAll()
TaoPhieuNhap(NhapKho nhap)
TinhTongTien(NhapKho nhap)
GetChiTietNhap(int maNhap)
```

### Quy trình nghiệp vụ

1.  Người dùng tạo phiếu nhập.
2.  Chọn sản phẩm, nhập số lượng và đơn giá.
3.  Thêm một hoặc nhiều sản phẩm vào danh sách chi tiết.
4.  BUS kiểm tra dữ liệu.
5.  Khi xác nhận, DAL lưu phiếu nhập và các chi tiết.
6.  Cập nhật số lượng tồn của từng sản phẩm.
7.  Hoàn tất giao dịch.

Ví dụ: Sản phẩm A đang tồn 20, nhập thêm 15 thì tồn mới là 35.

**Yêu cầu kỹ thuật:** Lưu phiếu, lưu chi tiết và tăng tồn kho trong cùng
transaction. Nếu có thao tác lỗi, rollback toàn bộ.

**Sản phẩm bàn giao:** Form nhập kho hỗ trợ nhiều sản phẩm trên một
phiếu, lưu lịch sử và cập nhật tồn kho chính xác.

## 4.3. Thành viên 3 -- Quản lý xuất kho

**Mục tiêu:** Lập phiếu xuất, kiểm tra tồn kho và cập nhật số lượng sau
khi xuất.

### Chức năng

  STT   Chức năng        Mô tả
  ----- ---------------- --------------------------------------
  1     Tạo phiếu xuất   Tạo phiếu mới
  2     Chọn sản phẩm    Chọn sản phẩm cần xuất
  3     Kiểm tra tồn     Hiển thị số lượng tồn hiện tại
  4     Nhập số lượng    Nhập số lượng muốn xuất
  5     Thêm chi tiết    Thêm sản phẩm vào phiếu
  6     Lưu phiếu        Lưu phiếu và chi tiết xuất
  7     Xem lịch sử      Xem danh sách phiếu xuất và chi tiết

### Giao diện FrmXuatKho

  Tên control      Loại             Chức năng
  ---------------- ---------------- -----------------------
  txtMaXuat        TextBox          Mã phiếu xuất
  dtpNgayXuat      DateTimePicker   Ngày xuất
  cboSanPham       ComboBox         Chọn sản phẩm
  txtTonKho        TextBox          Tồn hiện tại, chỉ đọc
  txtSoLuongXuat   TextBox          Số lượng xuất
  txtDonGia        TextBox          Đơn giá xuất
  dgvChiTietXuat   DataGridView     Danh sách chi tiết
  lblTongTien      Label            Tổng tiền phiếu
  btnThemSP        Button           Thêm sản phẩm
  btnXoaSP         Button           Xóa dòng chi tiết
  btnLuuPhieu      Button           Lưu phiếu
  btnHuy           Button           Hủy thao tác

### File phụ trách

``` text
GUI:    FrmXuatKho.cs
BUS:    XuatKhoBUS.cs
DAL:    XuatKhoDAO.cs
Entity: XuatKho.cs, ChiTietXuat.cs
```

### Phương thức đề xuất

**XuatKhoDAO.cs**

``` csharp
GetAll()
GetById(int maXuat)
GetDetails(int maXuat)
InsertReceipt(XuatKho xuat)
```

**XuatKhoBUS.cs**

``` csharp
GetAll()
TaoPhieuXuat(XuatKho xuat)
KiemTraTonKho(int maSP, int soLuong)
TinhTongTien(XuatKho xuat)
GetChiTietXuat(int maXuat)
```

### Quy trình nghiệp vụ

1.  Người dùng tạo phiếu xuất.
2.  Chọn sản phẩm và nhập số lượng.
3.  Hiển thị tồn kho hiện tại.
4.  BUS kiểm tra số lượng xuất hợp lệ.
5.  Khi xác nhận, kiểm tra tồn kho lại trong transaction.
6.  Lưu phiếu và chi tiết xuất.
7.  Giảm tồn kho.
8.  Hoàn tất giao dịch.

Ví dụ: Sản phẩm A đang tồn 35, xuất 10 thì tồn còn 25. Nếu yêu cầu xuất
40 thì hệ thống từ chối.

**Yêu cầu kỹ thuật:** Phải kiểm tra tồn kho tại thời điểm lưu phiếu,
không chỉ kiểm tra khi chọn sản phẩm. Cần xử lý trường hợp một sản phẩm
được thêm nhiều dòng trong cùng phiếu để tổng số lượng xuất không vượt
tồn.

**Sản phẩm bàn giao:** Form xuất kho hỗ trợ nhiều sản phẩm, kiểm soát
tồn kho và cập nhật số lượng chính xác.

## 4.4. Thành viên 4 -- Thống kê và báo cáo

**Mục tiêu:** Tổng hợp dữ liệu sản phẩm, nhập kho và xuất kho để hỗ trợ
người quản lý theo dõi tình hình kho.

### Chức năng

  STT   Chức năng           Mô tả
  ----- ------------------- ---------------------------------------------
  1     Tổng sản phẩm       Đếm số sản phẩm đang quản lý
  2     Tổng tồn kho        Tính tổng số lượng tồn
  3     Thống kê nhập       Thống kê số phiếu, số lượng và giá trị nhập
  4     Thống kê xuất       Thống kê số phiếu, số lượng và giá trị xuất
  5     Cảnh báo tồn        Liệt kê sản phẩm sắp hết/hết hàng
  6     Lọc thời gian       Thống kê theo khoảng ngày
  7     Lịch sử giao dịch   Xem danh sách phiếu nhập và xuất

### Giao diện FrmThongKe

**Khu vực tổng quan:**

-   Tổng số sản phẩm.
-   Tổng số lượng tồn kho.
-   Tổng số phiếu nhập.
-   Tổng số phiếu xuất.

**Bộ lọc thời gian:**

-   `dtpTuNgay`: Từ ngày.
-   `dtpDenNgay`: Đến ngày.
-   `btnThongKe`: Thực hiện thống kê.

**Biểu đồ:**

-   Số lượng nhập và xuất theo thời gian.
-   Giá trị nhập và xuất theo thời gian.

**Danh sách cảnh báo:**

-   Mã sản phẩm.
-   Tên sản phẩm.
-   Số lượng tồn.
-   Trạng thái.

### File phụ trách

``` text
GUI:    FrmThongKe.cs
BUS:    ThongKeBUS.cs
DAL:    ThongKeDAO.cs
Entity: BaoCao.cs (DTO, nếu cần)
```

### Phương thức đề xuất

**ThongKeDAO.cs**

``` csharp
GetTongSanPham()
GetTongTonKho()
GetTongPhieuNhap(DateTime tuNgay, DateTime denNgay)
GetTongPhieuXuat(DateTime tuNgay, DateTime denNgay)
GetSanPhamSapHetHang()
GetThongKeNhapXuat(DateTime tuNgay, DateTime denNgay)
```

**ThongKeBUS.cs**

``` csharp
ThongKeTongQuan()
ThongKeTheoThoiGian(DateTime tuNgay, DateTime denNgay)
CanhBaoTonKho()
```

### Quy tắc cảnh báo minh họa

  Số lượng tồn   Trạng thái
  -------------- --------------
  0              Hết hàng
  1--10          Sắp hết hàng
  Trên 10        Bình thường

Ngưỡng cảnh báo có thể được nhóm thống nhất hoặc cho phép cấu hình.

**Sản phẩm bàn giao:** Form thống kê lấy dữ liệu thực tế từ MySQL, lọc
thời gian, hiển thị biểu đồ và cảnh báo hàng sắp hết.

## 5. Bảng phân công tổng hợp

  --------------------------------------------------------------------------
  Thành viên     GUI            BUS            DAL            Entity
  -------------- -------------- -------------- -------------- --------------
  Thành viên 1   FrmSanPham     SanPhamBUS     SanPhamDAO     SanPham

  Thành viên 2   FrmNhapKho     NhapKhoBUS     NhapKhoDAO     NhapKho,
                                                              ChiTietNhap

  Thành viên 3   FrmXuatKho     XuatKhoBUS     XuatKhoDAO     XuatKho,
                                                              ChiTietXuat

  Thành viên 4   FrmThongKe,    ThongKeBUS     ThongKeDAO     BaoCao
                 FrmMain                                      
  --------------------------------------------------------------------------

### 5.1. Các công việc dùng chung

  -----------------------------------------------------------------------
  Công việc                           Người phụ trách
  ----------------------------------- -----------------------------------
  Thống nhất yêu cầu và database      Cả nhóm

  Tạo Solution và project             Thành viên 1

  Cấu hình Entity Framework, MySQL    Thành viên 1

  AppDbContext.cs                     Thành viên 1

  Tạo và quản lý Migration            Thành viên 1, sau khi nhóm thống
                                      nhất Entity

  FrmMain.cs và tích hợp Form         Thành viên 4

  Kiểm thử tích hợp                   Cả nhóm

  Báo cáo và slide                    Cả nhóm, chia nội dung theo chức
                                      năng
  -----------------------------------------------------------------------

Các thành viên vẫn cần phối hợp khi thay đổi Entity hoặc quy tắc nghiệp
vụ. Không tự ý sửa cấu trúc database mà không thông báo cho nhóm.

## 6. Quy định làm việc chung

### 6.1. Quy tắc đặt tên

  Thành phần     Quy tắc               Ví dụ
  -------------- --------------------- ------------
  Form           Frm + tên chức năng   FrmSanPham
  BUS            Tên chức năng + BUS   SanPhamBUS
  DAO            Tên chức năng + DAO   SanPhamDAO
  Entity         Tên đối tượng         SanPham
  Button         btn + hành động       btnThem
  TextBox        txt + nội dung        txtTenSP
  ComboBox       cbo + nội dung        cboSanPham
  DataGridView   dgv + nội dung        dgvSanPham

### 6.2. Nguyên tắc phân tầng

-   GUI chỉ xử lý hiển thị, nhận dữ liệu và gọi BUS.
-   BUS xử lý quy tắc nghiệp vụ và kiểm tra dữ liệu.
-   DAL chịu trách nhiệm truy vấn và cập nhật dữ liệu.
-   Entity chỉ mô tả dữ liệu và quan hệ.
-   Không gọi DAO trực tiếp từ GUI.
-   Không tạo nhiều cấu hình DbContext khác nhau cho cùng database.

### 6.3. Quản lý Migration

-   Dùng chung một `AppDbContext`.
-   Dùng chung một database `QuanLyKhoHang`.
-   Cả nhóm thống nhất Entity trước khi tạo Migration.
-   Migration được tạo và quản lý tập trung trong DAL.
-   Không để nhiều thành viên tạo Migration độc lập trên các nhánh rồi
    ghép tùy tiện.
-   Khi thay đổi Entity, thông báo cho người quản lý DAL để tạo
    Migration mới.

### 6.4. Quản lý mã nguồn bằng Git

Đề xuất cấu trúc nhánh:

``` text
main
├── feature/san-pham
├── feature/nhap-kho
├── feature/xuat-kho
└── feature/thong-ke
```

Mỗi thành viên làm việc trên nhánh riêng, commit thường xuyên và tạo
Pull Request trước khi ghép vào `main`. Không commit mật khẩu MySQL hoặc
thông tin nhạy cảm lên repository.

## 7. Kế hoạch thực hiện trong 4 tuần

### Tuần 1 -- Phân tích và xây dựng nền tảng

**Cả nhóm:**

-   Thống nhất yêu cầu bốn chức năng.
-   Thiết kế database và quan hệ bảng.
-   Tạo Solution gồm bốn project.
-   Khai báo Entity và navigation properties.

**Thành viên 1:**

-   Cấu hình Entity Framework Core.
-   Cấu hình MySQL.
-   Tạo AppDbContext và Migration.

**Kết quả:** Cấu trúc project và database hoạt động.

### Tuần 2 -- Phát triển chức năng

-   Thành viên 1: Quản lý sản phẩm.
-   Thành viên 2: Quản lý nhập kho.
-   Thành viên 3: Quản lý xuất kho.
-   Thành viên 4: Thống kê và FrmMain.

**Kết quả:** Các Form và nghiệp vụ chính được xây dựng.

### Tuần 3 -- Tích hợp và kiểm thử

-   Kết nối GUI với BUS.
-   Kiểm tra BUS và DAL.
-   Kiểm tra nhập kho làm tăng tồn.
-   Kiểm tra xuất kho làm giảm tồn.
-   Kiểm tra báo cáo lấy dữ liệu chính xác.
-   Sửa lỗi phát sinh khi tích hợp.

**Kết quả:** Bốn chức năng hoạt động đồng bộ.

### Tuần 4 -- Hoàn thiện và chuẩn bị bảo vệ

-   Chỉnh sửa giao diện.
-   Kiểm thử các trường hợp lỗi.
-   Viết báo cáo Word.
-   Chụp ảnh giao diện.
-   Chuẩn bị slide.
-   Phân chia nội dung thuyết trình.

**Kết quả:** Project hoàn chỉnh để nộp và demo.

## 8. Các trường hợp kiểm thử quan trọng

  Chức năng   Trường hợp kiểm thử               Kết quả mong muốn
  ----------- --------------------------------- -----------------------
  Sản phẩm    Thêm sản phẩm hợp lệ              Thêm thành công
  Sản phẩm    Để trống tên                      Thông báo lỗi
  Sản phẩm    Nhập giá âm                       Không chấp nhận
  Sản phẩm    Thêm mã trùng                     Không cho phép
  Nhập kho    Nhập 20 sản phẩm                  Tồn tăng 20
  Nhập kho    Nhập số lượng âm                  Thông báo lỗi
  Nhập kho    Lưu phiếu không có chi tiết       Không cho phép
  Xuất kho    Xuất số lượng hợp lệ              Tồn giảm tương ứng
  Xuất kho    Xuất vượt tồn                     Không cho phép
  Xuất kho    Hai dòng cùng sản phẩm vượt tồn   Không cho phép
  Thống kê    Lọc theo khoảng ngày              Hiển thị đúng dữ liệu
  Thống kê    Sản phẩm tồn bằng 0               Hiển thị hết hàng

## 9. Kịch bản demo tổng thể

Đây là kịch bản nên dùng khi trình bày trước giảng viên vì thể hiện sự
liên kết của cả bốn chức năng.

Giả sử nhóm tạo sản phẩm A:

  Bước   Thao tác                Tồn kho
  ------ --------------------- ---------
  1      Tạo sản phẩm A                0
  2      Nhập 100 sản phẩm A         100
  3      Xuất 30 sản phẩm A           70
  4      Mở thống kê                  70

Kết quả cuối cùng: Số lượng tồn kho của sản phẩm A là **70**.

## 10. Checklist bàn giao

### Thành viên 1 -- Quản lý sản phẩm

-   [ ] Entity SanPham hoàn chỉnh.
-   [ ] SanPhamDAO và SanPhamBUS.
-   [ ] FrmSanPham hoàn chỉnh.
-   [ ] CRUD hoạt động.
-   [ ] Tìm kiếm và lọc hoạt động.
-   [ ] Kiểm thử dữ liệu sản phẩm.

### Thành viên 2 -- Quản lý nhập kho

-   [ ] Entity NhapKho và ChiTietNhap.
-   [ ] NhapKhoDAO và NhapKhoBUS.
-   [ ] FrmNhapKho hoàn chỉnh.
-   [ ] Lưu được phiếu nhiều sản phẩm.
-   [ ] Tồn kho tăng chính xác.
-   [ ] Kiểm thử transaction.

### Thành viên 3 -- Quản lý xuất kho

-   [ ] Entity XuatKho và ChiTietXuat.
-   [ ] XuatKhoDAO và XuatKhoBUS.
-   [ ] FrmXuatKho hoàn chỉnh.
-   [ ] Kiểm tra tồn kho trước khi xuất.
-   [ ] Tồn kho giảm chính xác.
-   [ ] Không cho xuất vượt tồn.

### Thành viên 4 -- Thống kê và báo cáo

-   [ ] Entity BaoCao nếu cần.
-   [ ] ThongKeDAO và ThongKeBUS.
-   [ ] FrmThongKe hoàn chỉnh.
-   [ ] Thống kê theo thời gian.
-   [ ] Cảnh báo hàng sắp hết.
-   [ ] Tích hợp FrmMain.
-   [ ] Kiểm thử tổng thể.

## 11. Kết luận và khuyến nghị

Phương án phù hợp là chia bốn thành viên theo bốn chức năng nghiệp vụ,
mỗi người phụ trách phần GUI, BUS, DAL và Entity liên quan đến chức năng
của mình.

Tuy nhiên, phần nền tảng gồm database, Entity dùng chung, AppDbContext
và Migration cần được thống nhất tập trung. Đây là điều kiện quan trọng
để tránh xung đột khi tích hợp.

**Thứ tự triển khai khuyến nghị:**

1.  Cả nhóm thống nhất database và Entity.
2.  Thành viên 1 cấu hình EF Core và Migration.
3.  Bốn thành viên phát triển chức năng theo phân công.
4.  Tích hợp các Form vào FrmMain.
5.  Kiểm thử luồng sản phẩm → nhập kho → xuất kho → thống kê.
6.  Hoàn thiện báo cáo và chuẩn bị bảo vệ.
