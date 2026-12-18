# ASPNET-DK24TTK8-NguyenThiMaiThi-WebsiteKhmer
# VanHoaLeHoiKhmer

VanHoaLeHoiKhmer là website giới thiệu các lễ hội của cộng đồng Khmer Nam Bộ. Người xem có thể tìm theo tiêu đề hoặc mô tả ngắn, lọc theo loại lễ hội và xem thông tin về thời gian tổ chức, địa điểm, ý nghĩa văn hóa và thư viện ảnh.

## Sinh viên thực hiện

| Thông tin | Nội dung |
| --- | --- |
| Họ và tên | Nguyễn Thị Mai Thi |
| Lớp | DK24TTK8 |
| Mã sinh viên | 170124870 |
| Email | thintm070994@tvu-onschool.edu.vn |

## Chức năng

- **Khách vãng lai** có thể tra cứu lễ hội công khai, đăng ký, đăng nhập và yêu cầu đặt lại mật khẩu.
- **Người dùng đã đăng nhập** có thể cập nhật hồ sơ, đổi mật khẩu và xem, thêm hoặc bỏ lễ hội yêu thích.
- **Quản trị viên** có các thao tác hồ sơ và yêu thích của người dùng đã đăng nhập. Khu vực Admin hỗ trợ quản lý lễ hội, loại lễ hội và thư viện ảnh, tra cứu tài khoản và xem số liệu trên trang Tổng quan.

Lễ hội được công khai khi có cờ hiển thị bật và loại tương ứng đang hoạt động.

Dự án sử dụng **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core 10** và **SQL Server**. Phần giao diện được xây dựng bằng Razor, Bootstrap 5 và jQuery.

## Cài đặt và chạy trên máy cá nhân

Hướng dẫn này dành cho máy Windows. Giải nén toàn bộ gói trước khi chạy. Thư mục ngoài cùng chứa `README.md`, `src` và `database`. Mã nguồn nằm trong `src`. Khi tạo cơ sở dữ liệu mới bằng EF Core, bạn có thể bỏ qua thư mục `database`.

### 1. Kiểm tra môi trường

Cài .NET 10 SDK và SQL Server Database Engine. Nếu có `global.json` đi kèm, dùng SDK 10.0.201 hoặc bản mới hơn trong dòng 10.0 phù hợp với cấu hình đó. Nếu dùng Visual Studio, chọn phiên bản hỗ trợ .NET 10 và cài workload **ASP.NET and web development**.

Mở PowerShell tại thư mục chứa README và chạy lần lượt các lệnh sau để vào đúng thư mục dự án, kể cả khi có thêm một thư mục con bên trong `src`.

```powershell
$sln = Get-ChildItem .\src -Recurse -Filter VanHoaLeHoiKhmer.sln -File | Select-Object -First 1
if ($sln) { Set-Location -LiteralPath $sln.DirectoryName } else { throw "Khong tim thay solution trong src" }
dotnet --version
Get-Service -Name 'MSSQL*'
```

Nếu lệnh tìm solution báo lỗi, kiểm tra lại vị trí mở PowerShell và thư mục đã giải nén. Nếu dùng SQL Server cục bộ, kiểm tra dịch vụ tương ứng có trạng thái `Running`. Nếu dùng máy chủ từ xa, xác nhận địa chỉ và quyền truy cập với người quản trị.

### 2. Kết nối cơ sở dữ liệu

Từ thư mục chứa `VanHoaLeHoiKhmer.sln`, mở `VanHoaLeHoiKhmer\appsettings.json`. Sửa giá trị `ConnectionStrings.DefaultConnection` cho đúng máy. Ví dụ sau dùng tài khoản Windows hiện tại và SQL Server mặc định trên máy cá nhân.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=van_hoa_le_hoi_khmer;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True"
}
```

- Với dịch vụ `MSSQLSERVER`, giữ `Server=localhost`.
- Với dịch vụ `MSSQL$SQLEXPRESS`, dùng `Server=.\\SQLEXPRESS` trong JSON. Nếu tên instance khác, thay `SQLEXPRESS` bằng tên sau dấu `$`.

Tài khoản Windows chạy ứng dụng cần quyền tạo cơ sở dữ liệu mới và cập nhật lược đồ. Nếu đã có dữ liệu từ phiên bản cũ, đọc mục **Nâng cấp cơ sở dữ liệu** trước khi chạy. Không chạy lệnh đổi tên khi cài mới.

### 3. Chạy website

Tiếp tục trong cửa sổ PowerShell ở bước 1. Lần đầu khôi phục gói cần kết nối tới nguồn NuGet nếu máy chưa có các gói cần thiết.

```powershell
dotnet restore VanHoaLeHoiKhmer.sln
dotnet run --project VanHoaLeHoiKhmer --launch-profile http
```

Profile `http` chạy với cấu hình phát triển. Mặc định, cấu hình này tự áp dụng migration, tạo tài khoản quản trị khi cơ sở dữ liệu chưa có tài khoản vai trò Admin và thêm lễ hội mẫu khi cả hai bảng loại lễ hội và lễ hội đều trống. Mở [http://localhost:5064](http://localhost:5064) hoặc địa chỉ ghi sau dòng `Now listening on` trong terminal. Nhấn **Ctrl+C** để dừng.

**Chạy bằng Visual Studio.** Sau khi cấu hình SQL Server, vào thư mục `src`, tìm và mở `VanHoaLeHoiKhmer.sln`, đặt `VanHoaLeHoiKhmer` làm **Startup Project**, chọn profile **http** rồi nhấn **Ctrl+F5**.

## Nâng cấp cơ sở dữ liệu

Tên mặc định mới là `van_hoa_le_hoi_khmer`. Sáu bảng nghiệp vụ thuộc schema `dbo` dùng tên số ít viết thường, không dấu, phân cách bằng dấu gạch dưới. Tên cột chỉ rõ ý nghĩa nghiệp vụ, ví dụ `dang_hoat_dong` cho trạng thái hoạt động, `dang_hien_thi` cho cờ hiển thị và hậu tố `_luc_utc` cho thời điểm UTC. Tên khóa và chỉ mục dùng tiền tố `pk_`, `fk_`, `ux_` và `ix_`. EF Core tiếp tục dùng `__EFMigrationsHistory` để quản lý lịch sử.

1. Sao lưu cơ sở dữ liệu hiện có và thư mục `wwwroot/uploads`. Dừng ứng dụng và đóng các kết nối dùng cơ sở dữ liệu cũ.
2. Trên đúng instance SQL Server, chạy tệp `DoiTenCoSoDuLieu.sql` nếu có trong gói dự án từ kết nối tới `master`. Nếu cơ sở dữ liệu cũ có tên tùy chỉnh, thay `VanHoaLeHoiKhmerCore` bằng tên thực tế trong đoạn lệnh. SQL Server yêu cầu tài khoản được cấp quyền đổi tên cơ sở dữ liệu.
3. Kiểm tra `DefaultConnection` trỏ tới `van_hoa_le_hoi_khmer`. Từ thư mục solution, khởi động profile **http** với cấu hình phát triển mặc định. Migration đổi tên bảng, cột, khóa và chỉ mục tại chỗ, giữ dữ liệu, mã định danh và quan hệ hiện có.

## Tài khoản quản trị dùng thử

Khi tạo cơ sở dữ liệu mới ở chế độ phát triển với cấu hình mặc định, ứng dụng tạo tài khoản quản trị sau:

| Thông tin đăng nhập | Giá trị |
| --- | --- |
| Email | `adminkhmer@gmail.com` |
| Mật khẩu | `Khmer@2026` |

Sau khi đăng nhập, quản trị viên được chuyển đến `/Admin`. Với cơ sở dữ liệu đã có sẵn, dùng thông tin đăng nhập hiện tại của tài khoản quản trị.

