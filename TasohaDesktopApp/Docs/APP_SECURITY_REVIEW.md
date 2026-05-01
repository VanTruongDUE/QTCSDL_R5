# APP SECURITY REVIEW

- App dang nhap bang SQL Server Authentication.
- App luu password chi trong memory thong qua `Session`.
- Phase 4 da tat auto-login test va xoa thong tin dang nhap hardcode khoi cau hinh.
- App phan quyen theo role o `MainForm`.
- Moi form con van tu kiem tra role truoc khi cho phep su dung.
- App goi stored procedure va query co dinh bang `SqlParameter`.
- App khong cho nguoi dung nhap SQL truc tiep.
- App khong ghep chuoi SQL tu input cua nguoi dung.
- Tai khoan quyen thap chi thuc hien dung nghiep vu duoc cap.
- `StoredProcedureExecutor` su dung `Session.ConnectionString`, khong hardcode server, database, username, hoac password trong data layer.
