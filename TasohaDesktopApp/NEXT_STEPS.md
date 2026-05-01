# NEXT STEPS

## PHASE 1 - Xây dựng giao diện WinForms

- Tạo `LoginForm`
- Tạo `MainForm`
- Tạo `ProductForm`
- Tạo `SalesForm`
- Tạo `PurchaseForm`
- Tạo `ReportForm`
- Tạo `EmployeeForm`
- Tạo `SupplierForm`

## PHASE 2 - Kết nối SQL Server

- Tạo `AppConfig`
- Tạo `DbConnectionFactory`
- Đăng nhập bằng SQL Server Authentication
- Lưu session người dùng

## PHASE 3 - Áp dụng phân quyền R3

- `Admin_Tasoha` thấy toàn bộ chức năng
- `QuanLy_Tasoha` thấy chức năng quản lý và báo cáo
- `NV_BanHang` chỉ thấy sản phẩm và bán hàng
- `NV_NhapHang` chỉ thấy nhập hàng và nhà cung cấp

## PHASE 4 - Kết nối với R2

- Gọi stored procedure/function đã làm ở R2
- `ProductForm` gọi procedure sản phẩm
- `SalesForm` gọi procedure hóa đơn và chi tiết hóa đơn
- `PurchaseForm` gọi procedure phiếu nhập và chi tiết phiếu nhập
- `ReportForm` gọi procedure doanh thu - chi phí - lợi nhuận

## PHASE 5 - Liên kết với R4

- App kết nối SQL Server chính chứa `QL_TASOHA`
- Dữ liệu phát sinh từ app được backup theo Full Backup/Differential Backup
- Dữ liệu có thể được đồng bộ sang Subscriber thông qua Transactional Replication
- Trong tương lai có thể đổi connection string để kết nối Azure SQL Database

## PHASE 6 - Làm Web Dashboard phụ

- Sau khi app Desktop ổn định
- Web chỉ làm dashboard/tra cứu/báo cáo
- Web không thay thế app Desktop
