# Quy trình Git cho nhóm

Repository: [kaofuij/quanlykho](https://github.com/kaofuij/quanlykho).
Nhánh tích hợp là `main`. Không đưa trực tiếp phần chức năng chưa hoàn thiện vào nhánh này.

## 1. Nhận việc lần đầu

```powershell
git clone https://github.com/kaofuij/quanlykho.git
cd quanlykho
git switch main
git pull --ff-only origin main
```

Mỗi người chạy **một** lệnh tạo nhánh phù hợp, không chạy cả bốn:

| Thành viên | Lệnh |
| --- | --- |
| 1 | `git switch -c feature/san-pham` |
| 2 | `git switch -c feature/nhap-kho` |
| 3 | `git switch -c feature/xuat-kho` |
| 4 | `git switch -c feature/thong-ke` |

Nếu nhánh đã tồn tại, dùng `git switch <ten-nhanh>` hoặc lấy nhánh từ `origin`
thay vì tạo lại. Đọc file của mình trong [phân công](phan-cong/).

## 2. Làm việc và cập nhật nền tảng

Trước khi cập nhật, commit thay đổi đang làm hoặc cất tạm bằng `git stash`.
Chạy trên nhánh chức năng của mình:

```powershell
git fetch origin
git merge origin/main
dotnet restore QuanLyKhoHang.sln
dotnet build QuanLyKhoHang.sln --no-restore
```

Nếu xung đột, trao đổi với người sở hữu file, sửa rồi build lại; không chọn toàn
bộ phiên bản của một bên khi chưa hiểu thay đổi. Không dùng force push cho công việc thông thường.

## 3. Commit và gửi Pull Request

```powershell
git status
git add <cac-file-da-kiem-tra>
git diff --cached
git commit -m "feat: mo ta chuc nang da hoan thanh"
```

Các chỗ trong dấu `<...>` là nội dung cần thay, không phải lệnh để chạy nguyên văn.
Push nhánh hiện tại:

```powershell
git push -u origin HEAD
```

Trên GitHub, mở Pull Request với **base: main**, **compare: nhánh của mình**.
Mô tả chức năng, kết quả kiểm thử thật, ảnh Form nếu thay GUI, thay đổi schema/hợp đồng
và phần phụ thuộc còn thiếu. Dùng Draft PR cho công việc chưa đủ điều kiện ghép.
Nhờ thành viên khác review trước khi merge; đây là quy ước nhóm, chưa có branch
protection tự động được cấu hình.

## 4. Giảm xung đột

- Mỗi người sửa nhóm file trong tài liệu phân công; báo người sở hữu trước khi sửa chéo.
- TV1 quản lý `.sln`, `.csproj`, cấu hình chung, `AppDbContext` và migration.
- TV4 quản lý `FrmMain` và điều hướng. Không ghép thủ công nhiều bản Designer của cùng Form.
- Commit `.cs`, `.Designer.cs`, `.resx` cùng nhau khi thay giao diện.
- Thống nhất Entity trước; sau đó TV1 tạo migration. Không tạo migration song song.
- Cập nhật thay đổi hợp đồng phương thức trong tài liệu và trao đổi với bên gọi.
- Không commit `.vs/`, `bin/`, `obj/`, mật khẩu, database dump chứa dữ liệu thật.
- Trước mỗi PR: build và chạy các ca kiểm thử của chức năng, không đánh dấu đạt nếu chưa chạy.

## 5. Thứ tự ghép đề xuất

1. Các PR Entity của TV1/TV2/TV3, DTO của TV4.
2. PR nền tảng EF/context/migration của TV1.
3. PR chức năng sản phẩm, nhập kho, xuất kho; các thành viên cập nhật `main` giữa các đợt.
4. PR thống kê và tích hợp `FrmMain` của TV4.
5. PR sửa lỗi sau khi cả nhóm chạy kịch bản tích hợp.

Các Form có thể làm song song từ đầu. Chỉ ghép phần cần dữ liệu sau khi phụ thuộc
đã rõ hoặc ghi trạng thái chưa tích hợp trong Draft PR.
