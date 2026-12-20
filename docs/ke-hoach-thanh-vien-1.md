# Kế hoạch hoàn thành công việc thành viên 1

Trạng thái: **đã hoàn thành lập trình nền tảng và chức năng sản phẩm; chờ review/tích hợp nhóm**.
Ngày lập: 19/12/2026. Cập nhật tiến độ: 20/12/2026.
Mốc mã nguồn tham chiếu: `6eac2c7` trên `main`.

Mục tiêu: bàn giao nền tảng dữ liệu để cả nhóm cùng phát triển, sau đó hoàn thành
quản lý sản phẩm từ giao diện đến MySQL theo kiến trúc bốn tầng.

Môi trường đã xác nhận: phát triển tại máy hiện tại (macOS), người dùng có một
máy Windows khác để chạy thử WinForms. Cần chuẩn bị SDK/IDE và database trên
máy Windows trước mốc kiểm thử giao diện; không còn phải chờ tìm máy Windows.

## 1. Phạm vi và điều kiện hoàn thành

Phần việc gồm hai gói bàn giao:

| Gói | Nội dung | Được xem là hoàn thành khi |
| --- | --- | --- |
| A — Nền tảng chung | EF Core/MySQL, Entity SanPham, context, mapping năm bảng, cấu hình kết nối, công cụ và migration | Máy khác clone về, cấu hình kết nối, áp dụng migration và truy vấn được schema đúng |
| B — Quản lý sản phẩm | Entity, DAO, BUS, FrmSanPham, tìm kiếm/lọc, xóa hoặc ngừng kinh doanh | Thao tác thực tế trên Windows/MySQL đúng nghiệp vụ, qua kiểm thử và có hướng dẫn bàn giao |

Tiến độ hiện tại: gói A đã có năm Entity, EF/context/factory, mapping, migration
và bộ kiểm thử. Hiện 55/55 test nền tảng/sản phẩm đạt trên MySQL thật, kèm smoke test native Windows. Theo phạm vi được bổ sung ngày
20/12/2026, TV1 khai báo cả bốn Entity nhập/xuất; nghiệp vụ và Form vẫn do TV2/TV3
phụ trách. Gói B đã có DAO/BUS/Form, tìm/lọc kết hợp và runner Windows riêng.
Các checklist bên dưới ghi nhận tiến độ hiện tại;
xem [phân công TV1](phan-cong/thanh-vien-1-san-pham.md) để theo dõi phần đã xong.

Yêu cầu gốc: [phân công TV1](phan-cong/thanh-vien-1-san-pham.md),
[kiến trúc/database](kien-truc-va-database.md),
[hợp đồng phương thức](hop-dong-phuong-thuc.md),
[kịch bản kiểm thử](kiem-thu-tich-hop.md).

## 2. Cách triển khai đề xuất

| Phương án | Ưu điểm | Đánh đổi |
| --- | --- | --- |
| **Nền tảng trước, sản phẩm sau — khuyến nghị** | Cả nhóm sớm có một schema và cách kết nối thống nhất; dễ review từng phần | Phải nhận Entity phiếu/chi tiết từ TV2/TV3 sớm |
| Làm giao diện sản phẩm trước rồi nối dữ liệu | Có giao diện để xem sớm; làm được khi đang chờ Entity | Chưa giúp nhóm tích hợp DAO; có thể phải sửa binding sau khi chốt hợp đồng |
| TV1 làm luôn toàn bộ Entity dùng chung | Rút ngắn thời gian chờ khi các thành viên chưa bắt đầu | Thay đổi phân công; chỉ thực hiện khi nhóm thống nhất giao thêm phần Entity cho TV1 |

Chọn phương án đầu. Trong lúc chờ Entity, có thể làm song song thiết kế Form và
quy tắc kiểm tra dữ liệu; chưa tạo migration cho mô hình chưa hoàn chỉnh.

## 3. Các quyết định kỹ thuật dự kiến

Những lựa chọn này là đầu vào cho triển khai, chưa phải cấu hình đã cài đặt.

### Nền tảng và phiên bản

- Giữ `.NET 10` và bốn project hiện có, tránh đổi framework trong khi nhóm đang bắt đầu.
- Giữ MySQL 8.4 như quy ước dự án; mỗi người dùng database cục bộ tên `QuanLyKhoHang`.
- Chọn provider Oracle `MySql.EntityFrameworkCore` phiên bản ổn định `10.0.12`
  làm ứng viên. Nhóm dependency `net10.0` của gói yêu cầu EF Core từ `10.0.12`
  và `MySql.Data` từ `26.10.0`, theo [trang NuGet phiên bản này](https://www.nuget.org/packages/MySql.EntityFrameworkCore/10.0.12).
- Dự kiến pin `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`
  và local tool `dotnet-ef` cùng `10.0.12`. Bước đầu tiên phải thử restore/build
  và migration trên MySQL thật để xác nhận tổ hợp, không xem thông tin package
  là bằng chứng ứng dụng đã chạy. Chưa tự chuyển sang bản preview/provider khác.

Tài liệu MySQL xác nhận Connector/NET 26.10 hỗ trợ EF Core 10/.NET 10 và yêu cầu
MySQL Server 8.0 trở lên: [bảng hỗ trợ chính thức](https://dev.mysql.com/doc/connector-net/en/connector-net-entityframework-core.html).

### Kết nối và vòng đời context

- Dùng biến môi trường `QUANLYKHO_CONNECTION_STRING` cho ứng dụng và công cụ migration;
  có mẫu hướng dẫn cấu hình, không ghi giá trị thật vào repository.
- Tập trung cách đọc/kiểm tra cấu hình tại DAL. `App.config` rỗng hiện tại không
  tự cung cấp connection string; cập nhật tài liệu để người dùng không nhầm.
- Một context cho mỗi thao tác/transaction; dispose sau thao tác. Không giữ một
  context tĩnh xuyên suốt ứng dụng, không chia một context cho nhiều thao tác đồng thời.
- Có factory dùng lúc chạy và `IDesignTimeDbContextFactory<AppDbContext>` dùng
  cho EF CLI; hai đường dùng cùng provider/model/cấu hình.
- Chạy migration bằng DAL làm target/startup để không phải khởi chạy WinForms
  trên macOS. Dự kiến bật tạo runtime configuration cho DAL và xác minh EF CLI
  chạy được với project thư viện `net10.0` trước khi ghi lệnh bàn giao chính thức.

Design-time factory phù hợp khi startup phụ thuộc nền tảng, theo
[hướng dẫn Microsoft](https://learn.microsoft.com/en-us/ef/core/cli/dbcontext-creation).

### Bảo vệ dữ liệu nghiệp vụ

- Mapping tập trung ở DAL bằng Fluent API; Entity chỉ mô tả dữ liệu/quan hệ.
- Mã tự tăng; tên bắt buộc; chuỗi đúng độ dài; tiền `decimal(15,2)`;
  tồn mặc định 0; trạng thái mặc định đang kinh doanh.
- Khóa ngoại không cascade delete lịch sử khi xóa sản phẩm.
- Thêm sản phẩm luôn thiết lập tồn 0. Sửa chỉ cập nhật các trường được phép,
  không đánh dấu toàn bộ Entity từ Form là modified và không ghi đè tồn cũ.
- Xóa kiểm tra lại lịch sử tại lúc lưu: chưa có giao dịch thì xóa, có giao dịch
  thì ngừng kinh doanh. Xử lý cả trường hợp có phiếu mới phát sinh đồng thời;
  không để kiểm tra trước đó dẫn đến mất lịch sử hoặc báo thành công sai.
- Thống nhất với TV2/TV3 việc khóa dòng sản phẩm trong transaction và thứ tự khóa
  tăng dần theo mã nếu khóa nhiều sản phẩm. Phần tạo phiếu/tăng giảm tồn vẫn do
  TV2/TV3 triển khai; TV1 bàn giao quy ước và phối hợp kiểm thử.

## 4. Trình tự thực hiện

### Mốc 0 — Chốt môi trường và hợp đồng

**Công việc**

- [x] Tạo nhánh `feature/san-pham` từ `main` cập nhật; không phát triển trực tiếp trên `main`.
- [ ] Chuẩn bị .NET SDK 10/Visual Studio và workload desktop trên máy Windows đã có.
- [x] Kiểm tra .NET SDK, MySQL 8.4 và khả năng kết nối tới database phát triển.
- [x] Rà soát tên trường/navigation, API BUS/DAO và quy tắc xóa, sửa tồn theo tài liệu đã duyệt.
- [x] Bổ sung `NhapKho`, `ChiTietNhap`, `XuatKho`, `ChiTietXuat` theo phạm vi người dùng giao thêm.
- [x] Bàn giao cách khởi tạo DAO/BUS và quy ước transaction/khóa sản phẩm trong tài liệu.
- [ ] TV2/TV3 áp dụng và xác nhận quy ước khi tích hợp nghiệp vụ của họ.

**Đầu ra:** môi trường tái lập được trên máy phát triển và máy Windows kiểm thử,
cùng danh sách phụ thuộc rõ ràng. Kiểm tra mở solution và Designer trên Windows
sớm, trước khi hoàn thiện toàn bộ giao diện.

### Mốc 1 — Entity và cấu hình EF Core/MySQL

**File chính**

- Sửa `src/QuanLyKhoHang.Entity/SanPham.cs`.
- Sửa `src/QuanLyKhoHang.DAL/QuanLyKhoHang.DAL.csproj`.
- Thêm `.config/dotnet-tools.json` khi cài local tool.
- Dự kiến thêm `DAL/Configuration/DatabaseSettings.cs`,
  `DAL/AppDbContextFactory.cs`, `DAL/AppDbContextDesignTimeFactory.cs`.

**Công việc**

- [x] Khai báo đủ thuộc tính `SanPham` và collection navigation theo schema hiện có.
- [x] Thêm/pin package và công cụ như mục 3; xác nhận không có phiên bản xung đột.
- [x] Thiết lập nguồn connection string, kiểm tra thiếu cấu hình và cách thông báo lỗi.
- [x] Tách khởi tạo context dùng chung để các DAO khác có thể dùng cùng một cách.
- [x] Bổ sung/rà soát bốn Entity theo schema sau khi được người dùng đồng ý; giữ nghiệp vụ và Form cho TV2/TV3.

**Kiểm tra đạt:** restore/build được; dữ liệu tiếng Việt và chuỗi kết nối dùng đúng
provider; cấu hình sai được báo rõ và không đưa mật khẩu ra giao diện/log.

**Nếu Entity chưa về:** hoàn thiện phần cấu hình, thuộc tính `SanPham`, Designer
và validation trước; giữ các bước mapping/migration phụ thuộc ở trạng thái chờ.
Không bỏ kiểm tra lịch sử hoặc coi Entity rỗng là mô hình dữ liệu hoàn chỉnh.

### Mốc 2 — DbContext, mapping và migration đầu tiên

**Điều kiện vào:** cả năm Entity đã được nhóm duyệt và tích hợp theo quy trình Git.

**File chính**

- Sửa `DAL/AppDbContext.cs`, cấu hình DbSet cho năm Entity.
- Thêm `DAL/Configurations/` chứa mapping theo từng Entity.
- Thêm migration và model snapshot trong `DAL/Migrations/`.
- Cập nhật hướng dẫn cài đặt và README migration.

**Công việc**

- [x] Mapping PK tự tăng, FK, quan hệ, kiểu tiền, chuỗi, giá trị mặc định và quy tắc xóa.
- [x] Bảo đảm `BaoCao` không thành bảng; schema nghiệp vụ chỉ gồm năm bảng đã thống nhất.
- [x] Xác minh EF CLI tạo được context từ DAL mà không cần chạy GUI.
- [x] Tạo `InitialCreate`, đọc migration và SQL sinh ra trước khi áp dụng.
- [x] Áp dụng lên database kiểm thử mới, kiểm tra bảng nghiệp vụ cùng bảng lịch sử migration.
- [x] Chạy cập nhật lần nữa để xác nhận không tạo lại schema hoặc migration thừa.
- [x] Thử truy vấn sản phẩm và kiểm tra tên tiếng Việt, decimal, mặc định tồn/trạng thái.
- [x] Ghi đầy đủ lệnh cài tool, cấu hình kết nối, áp dụng migration cho thành viên khác.

**Kiểm tra đạt:** `NT-01`, `NT-02`, `NT-03`; một máy/database khác làm theo
tài liệu có thể dựng cùng schema. Không dùng `EnsureCreated()` thay quy trình migration.

**Bàn giao A:** phần nền tảng trong PR #1 gồm Entity SanPham, EF/context/config/mapping/migration
và tài liệu. Các Entity của người khác đi qua PR của người phụ trách hoặc một PR
chung đã thống nhất, để tránh tạo cùng nội dung trên nhiều nhánh.

### Mốc 3 — SanPhamDAO

**File chính:** `src/QuanLyKhoHang.DAL/SanPhamDAO.cs`.

**Công việc**

- [x] Triển khai `GetAll`, `GetById`, `Insert`, `Update`, `Delete`, `Search`, `Filter`
  theo kiểu trả về trong hợp đồng hiện có.
- [x] Truy vấn danh sách trả dữ liệu đã materialize, không đưa `IQueryable`/context lên GUI.
- [x] Truy vấn chỉ đọc không giữ tracking không cần thiết; trả danh sách rỗng hoặc `null` đúng hợp đồng.
- [x] Thêm trả mã đã lưu; sửa chỉ cập nhật tên, danh mục, đơn vị, giá và trạng thái cho phép.
- [x] Tìm theo mã hoặc tên; bộ lọc danh mục/trạng thái có lựa chọn tất cả.
- [x] Xóa/ngừng kinh doanh theo lịch sử nhập và xuất; xử lý cạnh tranh phát sinh giao dịch mới.
- [x] Lỗi kỹ thuật không bị chuyển thành list rỗng hoặc thông báo lưu thành công.

**Kiểm tra đạt:** thực hiện được trên MySQL thật, không xóa lịch sử và không
ghi đè tồn sau giao dịch. Thử dữ liệu lịch sử bằng fixture kiểm thử, không cần
triển khai nghiệp vụ nhập/xuất của TV2/TV3 để kiểm tra DAO sản phẩm.

### Mốc 4 — SanPhamBUS

**File chính:** `src/QuanLyKhoHang.BUS/SanPhamBUS.cs`.

**Công việc**

- [x] Triển khai đầy đủ API sản phẩm đã ghi trong hợp đồng.
- [x] Trim và kiểm tra tên; từ chối rỗng/toàn khoảng trắng và độ dài vượt schema.
- [x] Kiểm tra độ dài danh mục/đơn vị; giá không âm và nằm trong miền `decimal(15,2)`.
- [x] Thêm luôn tạo tồn 0; từ chối/sửa dữ liệu không cho phép theo quy tắc thống nhất.
- [x] Kiểm tra mã khi sửa/xóa; mã không tồn tại phải báo đúng, không im lặng thành công.
- [x] Phân biệt lỗi đầu vào, lỗi nghiệp vụ và lỗi truy cập dữ liệu để Form hiển thị phù hợp.
- [x] Bàn giao `GetById`, `GetAll`, lọc trạng thái cho TV2/TV3 dùng khi chọn sản phẩm.

**Kiểm tra đạt:** gọi BUS với dữ liệu sai không làm thay đổi database; dữ liệu hợp lệ
được chuyển xuống DAO; sửa thông tin không thay tồn. Không để validation chỉ tồn tại ở Form.

### Mốc 5 — FrmSanPham

**File chính:** `GUI/Forms/FrmSanPham.cs`, `.Designer.cs`, `.resx` nếu cần.

**Công việc**

- [x] Bố trí vùng thông tin sản phẩm, thao tác, tìm kiếm/bộ lọc và bảng danh sách.
- [x] Giữ tên control theo phân công; thêm hiển thị tồn chỉ đọc, trạng thái kinh doanh
  và bộ lọc danh mục/trạng thái với lựa chọn tất cả.
- [x] Mã chỉ đọc; không cho thêm/sửa/xóa trực tiếp trên DataGridView ngoài luồng BUS.
- [x] Chọn một dòng đưa dữ liệu lên vùng nhập; bật/tắt nút sửa/xóa theo lựa chọn.
- [x] Thêm/sửa qua BUS; parse giá phù hợp thiết lập số tiếng Việt và thông báo lỗi tại trường nhập.
- [x] Xác nhận trước xóa/ngừng kinh doanh; cập nhật nhãn/thông báo theo kết quả thực tế.
- [x] Tìm kiếm, lọc, làm mới và trạng thái không có kết quả hoạt động rõ ràng.
- [x] Ngăn bấm lưu liên tục; không hiển thị thành công khi database lỗi.
- [x] Thêm runner kiểm thử riêng tại `tests/QuanLyKhoHang.GUI.ManualRunner/`
  tham chiếu GUI và chỉ mở `FrmSanPham`; dùng trên Windows để thử độc lập với TV4.
  Giữ `GUI/Program.cs` khởi động `FrmMain` theo quy ước chung.

**Kiểm tra đạt:** chạy trên Windows, thao tác đầy đủ trên MySQL thật và không có
truy vấn DAO/context trong Form. TV4 nhận cách mở Form để tích hợp `FrmMain`.

Nếu muốn ghép từ khóa và hai bộ lọc cùng lúc, thống nhất thêm một API truy vấn
ở BUS/DAO và cập nhật hợp đồng trước khi làm; không tự tạo hành vi lọc khác nhau
ở mỗi tầng. Bản đầu có thể giữ hai thao tác tìm kiếm và lọc riêng theo API hiện tại.

### Mốc 6 — Kiểm thử, tích hợp và bàn giao

**Công việc**

- [x] Tạo bộ kiểm thử phù hợp cho quy tắc BUS và các bất biến quan trọng ở DAL;
  dự kiến đặt tại `tests/QuanLyKhoHang.Tests/`, không dùng test giả lập thay bằng chứng MySQL.
- [x] Dùng `QUANLYKHO_TEST_CONNECTION_STRING` trỏ riêng tới database kiểm thử;
  fixture tự tạo dữ liệu và dọn phần dữ liệu của test, không dùng database đang làm việc.
- [x] Chạy toàn bộ ca `NT-01..03`, `SP-01..07` trong tài liệu kiểm thử.
- [x] Thử thêm các ca dưới đây và ghi kết quả thực tế.
- [x] Build Release và tự động mở/thao tác Form trên Windows; xuất ảnh giao diện.
- [ ] Phối hợp TV2/TV3 kiểm tra việc chọn sản phẩm và thay đổi tồn sau giao dịch.
- [ ] Phối hợp TV4 tích hợp `FrmSanPham` vào `FrmMain`, kiểm tra đóng/mở/làm mới.
- [x] Ghi ảnh Form, kết quả test, cách cấu hình, các hạn chế còn lại trong PR sản phẩm.

| Ca bổ sung | Kết quả bắt buộc |
| --- | --- |
| Giá bằng 0, tên tiếng Việt, độ dài sát giới hạn | Chấp nhận nếu hợp lệ, lưu/đọc không sai |
| Giá vượt miền tiền hoặc chuỗi quá giới hạn | Từ chối rõ ràng trước khi lưu |
| Tạo bằng đầu vào chứa tồn khác 0 | Tồn được tạo vẫn bằng 0 theo quy tắc |
| Sửa sản phẩm đang có tồn từ dữ liệu Form cũ | Tồn trong database không bị ghi đè |
| Xóa sản phẩm có lịch sử nhập, có lịch sử xuất | Giữ lịch sử và chuyển ngừng kinh doanh |
| Phiếu mới phát sinh đồng thời với thao tác xóa | Không mất lịch sử; kết quả đúng và có thông báo phù hợp |
| Xóa/sửa mã đã bị máy khác xóa | Báo không tồn tại, không báo thành công giả |
| Mất kết nối trong thao tác | Không báo lưu thành công, không lộ thông tin kết nối |
| Dữ liệu rỗng, không chọn dòng, bấm lưu lặp | Form ổn định và không tạo bản ghi lặp do UI |

Không ghi ca chưa chạy là đạt. Nếu môi trường Windows/MySQL chưa được cài đủ hoặc Entity chưa sẵn,
ghi chính xác mốc đang chờ; phần đó chưa đủ điều kiện nghiệm thu.

**Bàn giao B:** phần sản phẩm trong PR #1 gồm DAO/BUS/Form, kiểm thử và tài liệu liên quan;
không kèm mã chức năng nhập/xuất/thống kê thuộc người khác.

## 5. Phối hợp với các thành viên

| Bên phối hợp | Cần nhận | Cần bàn giao |
| --- | --- | --- |
| TV2 | Hai Entity nhập và quy ước transaction/khóa sản phẩm | Context/mapping/migration, cách kết nối, API đọc sản phẩm |
| TV3 | Hai Entity xuất và quy ước transaction/khóa sản phẩm | Context/mapping/migration, cách kết nối, API đọc tồn hiện tại |
| TV4 | Quy ước mở Form và làm mới dữ liệu | FrmSanPham, API sản phẩm và schema ổn định |
| Cả nhóm | Duyệt schema và hợp đồng trước migration | Tài liệu tái lập môi trường, PR nền tảng và thông báo thay đổi |

Việc phối hợp ở đây là công việc cần thực hiện khi bắt đầu; chưa gửi thông báo
hoặc tự nhận thêm phần của các thành viên khác trong lần lập kế hoạch này.

### Chuyển bản kiểm thử sang máy Windows

1. Trên máy phát triển, commit từng mốc đã build được và push nhánh
   `feature/san-pham` khi bắt đầu giai đoạn triển khai.
2. Trên máy Windows, clone repository nếu chưa có; fetch và checkout đúng nhánh,
   ghi lại commit đang kiểm tra. Không dùng nhánh `main` cũ để thử chức năng mới.
3. Cài local tool theo manifest, cấu hình `QUANLYKHO_CONNECTION_STRING` trên
   chính máy Windows tới MySQL kiểm thử, rồi áp dụng migration đã commit.
4. Restore/build Release; chạy runner mở `FrmSanPham`, kiểm tra Form Designer
   và các ca giao diện. Chạy kiểm thử tích hợp với connection string test riêng.
5. Ghi commit, phiên bản MySQL/.NET, kết quả và ảnh về tài liệu/PR. Nếu phát hiện
   lỗi, sửa trên nhánh phát triển, push commit mới và chỉ chạy lại các ca liên quan.
6. Sau khi TV4 ghép điều hướng, thử thêm đường mở `FrmSanPham` từ `FrmMain`.

Không đưa mật khẩu kết nối của máy Windows lên GitHub. Không cần dùng database
chung giữa hai máy để chứng minh bàn giao: migration phải dựng được schema trên
database riêng và dữ liệu kiểm thử được tạo có kiểm soát.

## 6. Dự kiến thời lượng và thứ tự commit

Ước lượng để bố trí công việc: **7–9 buổi, mỗi buổi khoảng 2–3 giờ**, tùy mức
quen thuộc C#/EF và thời gian xử lý lỗi môi trường. Chưa tính thời gian chờ Entity
hoặc review. Máy Windows đã có, nhưng vẫn cần thời gian cài môi trường và chuyển
bản kiểm thử. Đây là ước lượng, không phải lịch đã cam kết.

| Khoảng thực hiện | Mục tiêu |
| --- | --- |
| Buổi 1 | Mốc 0, xác nhận package và hợp đồng, bắt đầu Entity/cấu hình |
| Buổi 2–3 | Mốc 1–2, kiểm tra migration và bàn giao PR nền tảng |
| Buổi 4 | Mốc 3, DAO và kiểm tra MySQL |
| Buổi 5 | Mốc 4, BUS và validation |
| Buổi 6–7 | Mốc 5, Form và thao tác thực tế trên Windows |
| Buổi 8–9 nếu cần | Mốc 6, xử lý ca lỗi/đồng thời, tích hợp và PR sản phẩm |

Các nhóm commit nên tách: Entity/hợp đồng → EF/cấu hình → mapping/migration →
DAO → BUS → Form → kiểm thử/tài liệu. Nền tảng và sản phẩm được tách commit trong PR #1 để review;
nhóm cập nhật main sau khi PR được duyệt và ghép.

## 7. Checklist nghiệm thu cuối cùng

- [x] Máy khác có thể áp dụng migration bằng tài liệu, không cần hỏi lại cách cấu hình.
- [x] Schema năm bảng đúng; DTO báo cáo không thành bảng; có đầy đủ migration/model snapshot.
- [x] Toàn bộ API sản phẩm theo hợp đồng đã được triển khai và dùng được từ phần khác.
- [x] CRUD, tìm kiếm, lọc, ngừng kinh doanh hoạt động trên Windows/MySQL.
- [x] Tồn luôn được bảo vệ khi thêm/sửa; lịch sử được bảo vệ khi xóa.
- [x] Có kết quả thật cho các ca kiểm thử nền tảng/sản phẩm và ca dữ liệu cạnh tranh.
- [x] Build Release thành công; Form đã chạy smoke test native Windows.
- [ ] Người dùng thử trên Windows cá nhân và mở Visual Studio Designer.
- [x] Không có mật khẩu/config cục bộ hoặc `bin/obj` trong commit.
- [x] Tài liệu và nội dung PR bàn giao đầy đủ phần nền tảng/sản phẩm.
- [ ] Nhóm review và ghép PR #1 vào main.

Người dùng đã duyệt triển khai và cho phép bổ sung bốn Entity nhập/xuất dùng
chung để hoàn thành nền tảng. Mốc nền tảng và DAO/BUS/Form sản phẩm đã được thực hiện, có kiểm thử và tài liệu
bàn giao. Review/merge, thử trên máy Windows cá nhân và tích hợp cùng nhóm vẫn
là các bước nghiệm thu tiếp theo, không thay phần nhập/xuất/thống kê của người khác.
