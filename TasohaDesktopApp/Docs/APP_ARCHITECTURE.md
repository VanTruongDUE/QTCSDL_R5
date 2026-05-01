# APP ARCHITECTURE

## Kiến trúc dự kiến

Người dùng  
-> WinForms App  
-> Service Layer  
-> Data Layer  
-> Stored Procedure  
-> SQL Server `QL_TASOHA`

## Vai trò từng tầng

- `Forms` chỉ xử lý giao diện, nhận thao tác từ người dùng và hiển thị kết quả.
- `Services` xử lý logic trung gian giữa giao diện và dữ liệu.
- `Data` xử lý kết nối database, truyền tham số và gọi stored procedure/function.
- `Stored Procedure` xử lý nghiệp vụ chính trong SQL Server để đồng bộ với phần R2.

## Định hướng tổ chức code

- Form không truy cập database trực tiếp.
- Service không chứa giao diện.
- Data không xử lý trình bày giao diện.
- Nghiệp vụ chính ưu tiên đặt trong SQL Server theo hướng đã làm ở R2.
