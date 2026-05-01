# Tasoha Desktop App

## Giới thiệu

Tasoha Desktop App là ứng dụng Desktop dự kiến xây dựng bằng C# WinForms để kết nối với cơ sở dữ liệu `QL_TASOHA` trên SQL Server cho đồ án Quản trị CSDL.

## Mục tiêu

- Xây dựng ứng dụng Desktop phục vụ quản lý hoạt động của quán TASOHA COFFEE.
- Kết nối và khai thác dữ liệu từ database `QL_TASOHA`.
- Tái sử dụng các thành phần đã thực hiện ở các phần trước của đồ án:
  - `R2`: stored procedure và function xử lý nghiệp vụ.
  - `R3`: xác thực, phân quyền, chống SQL Injection, mã hóa, audit.
  - `R4`: backup, replication và định hướng Azure.

## Vai trò của app trong R5

Trong R5, ứng dụng Desktop là lớp làm việc trực tiếp với người dùng cuối. App sẽ đóng vai trò:

- cung cấp giao diện thao tác nghiệp vụ;
- gọi các service trung gian;
- kết nối xuống tầng dữ liệu;
- sử dụng stored procedure/function đã có trong SQL Server;
- tuân thủ mô hình bảo mật và phân quyền của R3;
- sẵn sàng hoạt động với hạ tầng sẵn có từ R4.

## Công nghệ dự kiến

- C# Windows Forms
- .NET Framework 4.7.2 hoặc 4.8
- SQL Server
- `System.Data.SqlClient` hoặc `Microsoft.Data.SqlClient` ở giai đoạn sau
- Chưa sử dụng Entity Framework ở bước hiện tại

## Trạng thái hiện tại

Hiện tại project mới ở giai đoạn tạo khung ban đầu:

- đã tạo cấu trúc thư mục để chuẩn bị phát triển app Desktop;
- đã tạo các file placeholder cho Forms, Core, Data, Services, Models, Utils và Docs;
- chưa thiết kế giao diện WinForms;
- chưa kết nối database;
- chưa viết xử lý nghiệp vụ;
- chưa cấu hình tài khoản đăng nhập hoặc connection string thật.

## Cấu trúc chính

Project được tổ chức theo các nhóm chính:

- `Forms/`: chứa các form giao diện theo từng chức năng.
- `Core/`: cấu hình ứng dụng, session, vai trò người dùng.
- `Data/`: lớp kết nối SQL Server và thực thi stored procedure.
- `Services/`: tầng trung gian giữa giao diện và dữ liệu.
- `Models/`: mô hình dữ liệu dùng trong app.
- `Utils/`: các hàm tiện ích dùng chung.
- `Docs/`: tài liệu kiến trúc, bảo mật, tích hợp R2 và kết nối R4.

## Hướng phát triển tiếp theo

Bước tiếp theo nên thực hiện là `PHASE 1 - Xây dựng giao diện WinForms`, bắt đầu từ:

- `LoginForm`
- `MainForm`
- `ProductForm`
- `SalesForm`
- `PurchaseForm`
- `ReportForm`
- `EmployeeForm`
- `SupplierForm`

Sau đó mới tiếp tục đến kết nối SQL Server, phân quyền, gọi stored procedure và liên kết với R4 theo kế hoạch trong `NEXT_STEPS.md`.
