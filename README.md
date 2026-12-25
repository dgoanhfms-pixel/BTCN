# ASP.NET Core MVC (.NET 10) — Sakura Anime Store

> **Bài tập cá nhân môn Phát triển ứng dụng Thương mại Điện tử (UEH)**  
> **Sinh viên thực hiện:** Dương Thị Kim Oanh  
> **MSSV:** `89244020158`  
> **Lớp học phần:** `26C3INF50902701`  
> **Website triển khai (Somee):** http://uehptudw89244020158.somee.com

---

## 1. Mục tiêu website

**Sakura Anime Store** là website thương mại điện tử kinh doanh đĩa phim Anime điện ảnh bản quyền và ấn bản sưu tầm (Collector Edition, Artbook, OST) xây dựng trên **ASP.NET Core MVC (.NET 10)**. Hệ thống hỗ trợ trọn vẹn quy trình mua sắm trực tuyến: quản lý danh mục sản phẩm & thể loại Anime, tải lên ảnh poster, tìm kiếm – lọc – sắp xếp sản phẩm, giỏ hàng Session, đặt hàng lưu SQL Server và gửi email xác nhận tự động qua Gmail SMTP.

---

## 2. Công nghệ sử dụng

- **Nền tảng & Framework:** .NET 10 SDK (LTS), ASP.NET Core MVC
- **ORM & Cơ sở dữ liệu:** Entity Framework Core 10, Microsoft SQL Server (Somee.com)
- **Xác thực & Tài khoản:** ASP.NET Core Identity (`Individual Accounts`) kết hợp `IdentityEmailSender` (`IEmailSender`)
- **Quản lý giỏ hàng:** ASP.NET Core Session + `Newtonsoft.Json`
- **Gửi email:** `System.Net.Mail.SmtpClient` kết nối `smtp.gmail.com` (cổng 587, SSL/TLS với Google App Password)
- **Giao diện (Frontend):** Bootstrap 5, Bootstrap Icons, Google Fonts (`Quicksand`, `Be Vietnam Pro`), thiết kế responsive tương thích máy tính và điện thoại
- **Hosting:** Windows IIS trên Somee.com (`ASP.NET Core Module V2`)

---

## 3. Các chức năng chính

1. **Quản lý tài khoản (Identity):** Đăng ký, đăng nhập, đăng xuất, quản lý hồ sơ và khôi phục mật khẩu qua Gmail (`IdentityEmailSender`).
2. **Quản lý kho phim Anime (`Movies`):**
   - Hiển thị lưới sản phẩm responsive (1/2/3 cột), tìm kiếm theo từ khóa, lọc theo thể loại và sắp xếp (Mới nhất, Giá tăng/giảm, Đánh giá cao nhất).
   - Đầy đủ CRUD (Xem chi tiết, Thêm mới, Chỉnh sửa, Xóa) với Data Annotations và Custom Validation (`CheckDateGreaterThanTodayAttribute`, `GenreAttribute`).
   - Tự động khởi tạo dữ liệu cửa hàng gồm **4 thể loại Anime** và **6 sản phẩm đĩa phim Anime** kèm poster riêng (`DbInitializer`).
3. **Quản lý thể loại (`Genres`):** CRUD thể loại Anime và liên kết khóa ngoại với bảng `Movies`.
4. **Upload & hiển thị hình ảnh:** Tải ảnh poster lên `wwwroot/images/` với tên `Guid`, xem trước ảnh trên form Create/Edit, hỗ trợ ảnh mặc định `no-image.jpg` và giữ ảnh cũ khi chỉnh sửa.
5. **Giỏ hàng (Session):** Thêm vào giỏ, tăng/giảm số lượng, xóa sản phẩm, tính tổng tiền tự động và hiển thị tóm tắt trên thanh điều hướng (`Summary.cshtml`).
6. **Thanh toán (`Checkout`) & Email xác nhận:** Lưu đơn vào `HoaDons`, `ChiTietHoaDons`, `ShippingDetails`, gửi email xác nhận tới khách hàng và làm trống Session giỏ hàng.

---

## 4. Cấu trúc thư mục

```text
ASP-CORE/
├── README.md                              # Mô tả dự án và hướng dẫn chạy
├── SourceCode/                            # Mã nguồn ASP.NET Core MVC (.NET 10)
│   ├── 89244020158_DuongThiKimOanh.csproj
│   ├── Program.cs
│   ├── appsettings.example.json           # Tệp cấu hình mẫu (đã ẩn toàn bộ secrets)
│   ├── .gitignore                         # Loại trừ bin/, obj/, publish/, App_Data/, appsettings.json
│   ├── Controllers/                       # MoviesController, GenresController, HomeController
│   ├── Models/                            # Movie, Genre, HoaDon, ChiTietHoaDon, ShippingDetail
│   ├── Validation/                        # CheckDateGreaterThanTodayAttribute, GenreAttribute
│   ├── Data/                              # ApplicationDbContext, DbInitializer
│   ├── Extension/                         # SessionExtensions, EmailServiceNew, IdentityEmailSender
│   ├── Migrations/                        # InitialCreate, Movie, HoaDon, Shipping
│   ├── Views/                             # Giao diện Razor Views (Movies, Genres, Shared)
│   └── wwwroot/                           # CSS, JS, Bootstrap và ảnh poster Anime
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx    # Báo cáo kết quả thực hiện
    └── images/                            # Ảnh chụp màn hình minh chứng thực tế
```

---

## 5. Hướng dẫn cấu hình & chạy dự án

### Bước 1: Chuẩn bị môi trường
- Cài đặt **.NET 10 SDK** (`dotnet --version` hiển thị `10.0.xxx`).
- Cài đặt EF Core CLI (nếu cần chạy migration):
  ```bash
  dotnet tool install --global dotnet-ef --version "10.0.*"
  ```

### Bước 2: Cấu hình CSDL & Gmail (Secrets)
> **Lưu ý bảo mật:** Không commit `appsettings.json` chứa mật khẩu thật lên GitHub.

```bash
cd ASP-CORE/SourceCode
cp appsettings.example.json appsettings.json
```
Mở `appsettings.json` và điền chuỗi kết nối SQL Server (có `;TrustServerCertificate=True` ở cuối) cùng địa chỉ Gmail và **Google App Password** 16 ký tự của bạn.

### Bước 3: Khôi phục gói, cập nhật CSDL và chạy ứng dụng
```bash
dotnet restore
dotnet ef database update
dotnet dev-certs https --trust
dotnet run --launch-profile https
```
Mở trình duyệt theo địa chỉ `https://localhost:<port>` hiển thị trong terminal để trải nghiệm **Sakura Anime Store**.
