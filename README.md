# BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024
**Sinh viên:** Võ Tú Quang Huy | **MSSV:** 2387700024 | **Duy Tân University**

## Hướng dẫn cài đặt & chạy dự án

### Yêu cầu
- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB (đi kèm VS 2022)

### Các bước thực hiện

**1. Mở project**
```
Mở file: BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.sln
```

**2. Restore NuGet packages**
```
Tools → NuGet Package Manager → Restore NuGet Packages
```

**3. Tạo ảnh mặc định**
- Tạo hoặc copy ảnh bất kỳ vào: `wwwroot/images/courses/default.jpg`

**4. Chạy Migration để tạo database**
```powershell
# Trong Package Manager Console (Tools → NuGet → Package Manager Console):
Add-Migration InitialCreate
Update-Database
```

**5. Chạy dự án**
- Nhấn F5 hoặc Ctrl+F5

### Tài khoản mặc định
| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | admin    | Admin@123 |

Đăng ký thêm tài khoản qua `/Account/Register` → tự động gán role **Student**

### Cấu hình Google Login (Câu 9)
Trong `appsettings.json`, thay:
```json
"Authentication": {
  "Google": {
    "ClientId": "YOUR_GOOGLE_CLIENT_ID",
    "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
  }
}
```
Lấy ClientId/Secret tại: https://console.cloud.google.com → Credentials → OAuth 2.0

**Authorized redirect URIs:** `https://localhost:{port}/signin-google`

### Phân quyền (Câu 4)
| URL | Quyền |
|-----|-------|
| `/admin/**` | Admin only |
| `/courses` | Tất cả |
| `/enroll/**` | Student only |

### Cấu trúc dự án
```
Controllers/
  HomeController.cs       - Trang chủ + tìm kiếm + phân trang
  CoursesController.cs    - /courses (public)
  AdminController.cs      - /admin/** (Admin only) - CRUD + Dashboard
  AccountController.cs    - Register, Login, Google OAuth
  EnrollController.cs     - /enroll/** (Student only)
Data/
  ApplicationDbContext.cs - EF Core + Identity + Seed data
Models/
  Models.cs               - Category, Course, Enrollment
ViewModels/
  ViewModels.cs           - Register, Login, Dashboard VMs
Views/
  Home/Index.cshtml       - Trang chủ (Card + phân trang 5/trang)
  Courses/Index.cshtml    - Danh sách học phần (table)
  Admin/Dashboard.cshtml  - Thống kê admin
  Admin/Courses.cshtml    - CRUD list
  Admin/Create.cshtml     - Form tạo
  Admin/Edit.cshtml       - Form sửa
  Admin/Delete.cshtml     - Confirm xóa
  Account/Register.cshtml - Đăng ký
  Account/Login.cshtml    - Đăng nhập + Google
  Enroll/MyCourses.cshtml - Học phần của tôi
```
