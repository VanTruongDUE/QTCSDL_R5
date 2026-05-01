# R4 AVAILABILITY CONNECTION

## Kế hoạch liên kết với R4

- App kết nối SQL Server chính.
- Dữ liệu do app tạo ra nằm trong database `QL_TASOHA`.
- Backup bảo vệ dữ liệu phát sinh từ app.
- Replication đồng bộ dữ liệu sang server phụ.
- Azure là hướng mở rộng khi cần triển khai cloud.
- App chỉ cần đổi connection string khi chuyển từ local sang Azure.

## Ý nghĩa với ứng dụng Desktop

- App không cần tự xử lý logic backup hoặc replication.
- App chỉ cần làm đúng tầng kết nối và ghi dữ liệu chính xác vào database nguồn.
- Khi hạ tầng thay đổi, điểm điều chỉnh chính ở phía app là cấu hình kết nối.
