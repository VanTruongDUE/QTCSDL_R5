# SECURITY PLAN

## Kế hoạch áp dụng R3

- Đăng nhập bằng SQL Server Authentication.
- Phân quyền theo vai trò.
- Ẩn/hiện menu theo tài khoản.
- Không hardcode mật khẩu.
- Không nối chuỗi SQL từ input người dùng.
- Gọi stored procedure bằng parameter.
- Tài khoản quyền thấp chỉ được dùng đúng nghiệp vụ.

## Định hướng thực hiện trong app

- Thông tin đăng nhập chỉ dùng tại thời điểm xác thực hoặc lấy connection phù hợp.
- Quyền người dùng sẽ được lưu trong session của app sau khi đăng nhập thành công.
- Giao diện sẽ chỉ hiển thị các màn hình và chức năng tương ứng với vai trò được cấp.
