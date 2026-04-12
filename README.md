# ĐỒ ÁN MÔN HỌC: AN TOÀN VÀ BẢO MẬT HỆ THỐNG THÔNG TIN

## Tên đề tài: Xây dựng Hệ thống Quản lý Dữ liệu Trường Đại học tích hợp các cơ chế bảo mật nâng cao

### 1. Giới thiệu dự án
Dự án tập trung vào việc xây dựng một ứng dụng Winform quản lý dữ liệu trường đại học, thực thi các giải pháp bảo mật chuyên sâu trên nền tảng Oracle Database. Hệ thống không chỉ giải quyết các nghiệp vụ quản lý (nhân viên, sinh viên, học phần, đăng ký) mà còn áp dụng các chính sách bảo mật nghiêm ngặt để bảo vệ toàn vẹn và quyền riêng tư của dữ liệu theo các tiêu chuẩn an toàn thông tin.

### 2. Các cơ chế bảo mật cốt lõi
Hệ thống được thiết kế và triển khai dựa trên 5 trụ cột bảo mật chính:
* **RBAC (Role-Based Access Control):** Phân quyền dựa trên vai trò của người dùng (Sinh viên, Giảng viên, Giáo vụ, Trưởng khoa...).
* **VPD (Virtual Private Database):** Triển khai bảo mật mức dòng, đảm bảo người dùng chỉ truy cập được dữ liệu trong phạm vi quyền hạn và đơn vị trực thuộc.
* **OLS (Oracle Label Security):** Gán nhãn bảo mật cho dữ liệu để kiểm soát truy cập dựa trên mức độ nhạy cảm của thông tin.
* **Audit:** Thiết lập hệ thống truy vết toàn bộ các thao tác nhạy cảm trên cơ sở dữ liệu nhằm phục vụ công tác giám sát và hậu kiểm.
* **Recovery Data:** Cấu hình chế độ tự động sao lưu định kỳ và hỗ trợ khôi phục dữ liệu về một thời điểm cụ thể (Point-in-time recovery) để đảm bảo tính sẵn sàng.

### 3. Danh sách thành viên thực hiện

| MSSV | Họ và tên | Email liên hệ | Chức vụ |
| :--- | :--- | :--- | :--- |
| 22120365 | Nguyễn Thị Kiều Tiên | kieutien.vl.qtk@gmail.com | Nhóm trưởng |
| 22120019 | Bàn Hữu Bằng | banhuubang01@gmail.com | Thành viên |
| 22120095 | Nguyễn Xuân Hạnh | hanhtyr@gmail.com | Thành viên |
| 22120302 | Đặng Quý | dangquyy1108@gmail.com | Thành viên |

### 4. Hướng dẫn cài đặt và triển khai

#### Bước 1: Cấu hình Cơ sở dữ liệu
Yêu cầu sử dụng hệ quản trị cơ sở dữ liệu Oracle. Truy cập thư mục `sql_code` và chạy các tệp tin theo đúng trình tự dưới đây:
1.  `structure_db.sql`: Khởi tạo cơ sở dữ liệu, cấu trúc các bảng và tạo tài khoản người dùng.
2.  `insert_data.sql`: Nạp dữ liệu mẫu vào hệ thống.
3.  `data_security_policies.sql`: Thiết lập các chính sách bảo mật dữ liệu gồm RBAC, VPD.
4.  `OLS.sql`: Cấu hình các nhãn bảo mật Oracle Label Security.
5.  `Audit.sql`: Thiết lập các chính sách giám sát và truy vết dữ liệu.

#### Bước 2: Chạy ứng dụng
1.  Mở tệp `.sln` bằng Microsoft Visual Studio.
2.  Thực hiện Build và Run dự án.

### 5. Thông tin đăng nhập thử nghiệm

Để kiểm tra các chính sách bảo mật và phân quyền, có thể sử dụng các tài khoản sau:

* **Tài khoản Quản trị viên (Administrator):**
    * Tên đăng nhập: `admin`
    * Mật khẩu: `123`
* **Tài khoản Người dùng (Nhân viên hoặc Sinh viên):**
    * Tên đăng nhập: `[Mã ID của đối tượng]` (Ví dụ: Mã nhân viên hoặc Mã sinh viên).
    * Mật khẩu: `[Mã ID của đối tượng]`.

### 6. Công nghệ sử dụng
* **Ngôn ngữ:** C# (.NET Framework)
* **Giao diện:** Windows Forms (Winforms)
* **Hệ quản trị CSDL:** Oracle Database (Hỗ trợ các tính năng nâng cao: VPD, OLS, Audit, Backup & Recovery)

---
*Ghi chú: Đồ án này được thực hiện nhằm mục đích nghiên cứu và học tập cho môn An toàn Bảo mật Hệ thống Thông tin.*
