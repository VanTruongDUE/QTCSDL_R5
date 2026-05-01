# DATABASE INTEGRATION PLAN

## Mục tiêu kết nối với R2

- App không viết SQL động tùy tiện.
- App ưu tiên gọi stored procedure.
- Mỗi nút chức năng sau này sẽ tương ứng với procedure/function trong R2.

## Ánh xạ chức năng dự kiến

- Thêm sản phẩm -> procedure thêm sản phẩm
- Tạo hóa đơn -> procedure thêm hóa đơn
- Thêm chi tiết hóa đơn -> procedure thêm chi tiết hóa đơn
- Tạo phiếu nhập -> procedure thêm phiếu nhập
- Thêm chi tiết phiếu nhập -> procedure thêm chi tiết phiếu nhập
- Tính lợi nhuận -> procedure doanh thu - chi phí - lợi nhuận

## Nguyên tắc triển khai

- Forms gọi xuống `Services`.
- `Services` gọi xuống `Data`.
- `Data` thực thi stored procedure/function bằng tham số rõ ràng.
- Việc truy cập bảng trực tiếp chỉ xem xét khi thật sự cần và phải tuân thủ thiết kế database hiện có.
