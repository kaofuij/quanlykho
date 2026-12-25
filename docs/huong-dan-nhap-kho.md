# Nhập kho — hướng dẫn chạy và bảo vệ

## Chạy từ solution nhóm

Dùng MySQL đã áp dụng migration chung theo [hướng dẫn cài đặt](huong-dan-cai-dat.md). Nếu đã có 5 bảng nghiệp vụ và bảng lịch sử migration, không cần tạo lại database. Không chạy KhoTest.sql của bản mẫu vào database nhóm.

Trong PowerShell ở thư mục có QuanLyKhoHang.sln, nếu cửa sổ hiện tại đã có QUANLYKHO_CONNECTION_STRING thì chỉ cần chạy lệnh sau.

```powershell
dotnet run --project src/QuanLyKhoHang.GUI
```

Nếu vừa mở PowerShell mới, cấu hình lại trong phiên đó trước khi chạy. Thay root nếu tài khoản của bạn khác. Nhập mật khẩu khi PowerShell hỏi, không gửi mật khẩu hoặc chuỗi kết nối vào chat hay Git.

```powershell
$pass = Read-Host 'Mat khau MySQL' -AsSecureString
$cred = New-Object System.Management.Automation.PSCredential("root", $pass)
$cs = New-Object System.Data.Common.DbConnectionStringBuilder
$cs.set_ConnectionString('Server=127.0.0.1;Port=3306;Database=QuanLyKhoHang')
$cs['User ID'] = $cred.UserName
$cs['Password'] = $cred.GetNetworkCredential().Password
$env:QUANLYKHO_CONNECTION_STRING = $cs.ToString()
dotnet run --project src/QuanLyKhoHang.GUI
```

Để debug bằng F5, đóng Visual Studio sau khi lưu công việc, rồi mở solution từ PowerShell đã có biến môi trường bằng `Start-Process .\QuanLyKhoHang.sln`. Đặt QuanLyKhoHang.GUI làm Startup Project. IDE đang chạy từ trước có thể chưa nhận biến. Không dùng KHO_MYSQL hoặc DemoDAO trong solution chung.

Ở màn hình chính, mở Sản phẩm để tạo hàng đang kinh doanh nếu cần. Đóng cửa sổ sản phẩm rồi chọn Nhập kho. Phiếu lưu thành công sẽ thay đổi dữ liệu thật. Khi tập thử, nên dùng database riêng đã áp dụng migration.

## Xem giao diện và sự kiện

Trong Solution Explorer, mở QuanLyKhoHang.GUI → Forms → FrmNhapKho.cs. Dùng Shift + F7 để chỉnh giao diện, F4 để xem Properties, biểu tượng tia sét để xem sự kiện và F7 để xem code. File Designer quản lý bố cục và gắn sự kiện. Không đăng ký Click lần nữa trong constructor.

| Thao tác | Điểm đặt breakpoint bằng F9 | Điều cần giải thích |
|---|---|---|
| Mở Nhập kho | FrmMain.btnNhapKho_Click, FrmNhapKho_Shown | Program đăng ký dịch vụ qua AddQuanLyKho. DI truyền INhapKhoBUS và ISanPhamBUS. Constructor không tham số dành cho Designer. |
| Chọn sản phẩm | TaiSanPhamAsync, cboSanPham_SelectedIndexChanged | DisplayMember hiển thị HienThi. SelectedItem giữ mã, giá và tồn. Giá nhập tham khảo được điền vào nudDonGia. |
| Thêm hoặc xóa | btnThemSP_Click, btnXoaSP_Click, nhap_ListChanged | BindingList cập nhật bảng nháp và tổng tiền. Chưa có lệnh ghi MySQL. |
| Lưu | btnLuuPhieu_Click → ThucHienAsync → LuuAsync → NhapKhoBUS.TaoPhieuNhapAsync → NhapKhoDAO.InsertReceiptAsync | Khóa tab trong lúc chờ để không bấm lưu lặp. BUS kiểm tra toàn phiếu. DAO ghi trong transaction. Chỉ xóa nháp khi đã nhận mã. |
| Hủy | btnHuy_Click, FrmNhapKho_FormClosing | Xác nhận trước khi bỏ nháp. Phiếu đã lưu là lịch sử chỉ đọc. |
| Lọc theo ngày | tabs_SelectedIndexChanged, btnLoc_Click, LocAsync | Lấy từ đầu ngày bắt đầu đến trước 0 giờ hôm sau ngày kết thúc. |
| Đọc chi tiết | dgvPhieu_SelectionChanged, btnXemChiTiet_Click, XemAsync | Đổi dòng xóa chi tiết cũ. Chọn Xem chi tiết để tải lại theo mã phiếu. Đọc tên sản phẩm kể cả khi đã ngừng kinh doanh. |

Dùng F10 để chạy qua từng dòng, F11 để đi vào hàm, F5 để chạy tới breakpoint tiếp theo. Trong lúc dừng ở transaction, tránh để lâu vì MySQL đang giữ khóa sản phẩm.

## Ba câu hỏi khi bảo vệ

**Vì sao cần transaction?** DAO tăng tồn theo mã tăng dần trong một giao dịch, sau đó thêm đầu phiếu và chi tiết bằng SaveChangesAsync. Chỉ CommitAsync khi tất cả thành công. Nếu dòng thứ hai lỗi, RollbackAsync hoàn tác cả lần tăng tồn của dòng thứ nhất.

**Hai người nhập cùng lúc thì sao?** MySQL cộng vào tồn hiện tại bằng UPDATE có điều kiện. Với tồn 20, hai phiếu nhập 5 và 7 thành công sẽ cho tồn 32. Nếu sản phẩm không tồn tại, ngừng kinh doanh hoặc cộng vào sẽ vượt giới hạn int, không có dòng nào được cập nhật và giao dịch bị hủy.

**Vì sao gom mã mà vẫn giữ hai đơn giá?** Nhập 10 bút giá 5.000 và 5 bút giá 6.000 làm tồn tăng 15, nhưng lưu hai dòng riêng để tính đúng 80.000 đồng. Sửa giá tham khảo trong Sản phẩm không đổi đơn giá lịch sử. Tên hiển thị là tên hiện tại của sản phẩm.

## Kiểm thử

Chạy từ thư mục gốc. Lệnh đầu chạy các kiểm tra không cần MySQL. Lệnh thứ hai cần QUANLYKHO_TEST_CONNECTION_STRING theo [hướng dẫn cài đặt](huong-dan-cai-dat.md). Fixture dùng database tên ngẫu nhiên riêng cho bộ test và dọn database đó khi kết thúc.

```powershell
dotnet test tests/QuanLyKhoHang.DAL.Tests --filter Category=Unit
dotnet test tests/QuanLyKhoHang.DAL.Tests --filter FullyQualifiedName~NhapKho
```

Đối chiếu NK-01 đến NK-07 trong [kịch bản tích hợp](kiem-thu-tich-hop.md). Riêng NK-07, bấm lưu liên tục, xác nhận một lần rồi kiểm tra chỉ có một phiếu mới. TH-03 cần phối hợp khi có chức năng xuất kho.
