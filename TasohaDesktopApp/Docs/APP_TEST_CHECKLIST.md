# APP TEST CHECKLIST

## 1. Dang nhap
- [ ] Dang nhap bang `Admin_Tasoha`
- [ ] Dang nhap bang `QuanLy_Tasoha`
- [ ] Dang nhap bang `NV_BanHang`
- [ ] Dang nhap bang `NV_NhapHang`
- [ ] Sai mat khau thi hien thong bao loi
- [ ] Dang xuat quay lai `LoginForm`
- [ ] O mat khau duoc xoa sau khi dang xuat

## 2. Phan quyen MainForm
- [ ] `Admin` thay tat ca nut
- [ ] `QuanLy` thay san pham, ban hang, nhap nguyen lieu, bao cao, nhan vien, nha cung cap, nguyen lieu
- [ ] `NV_BanHang` chi thay san pham va ban hang
- [ ] `NV_NhapHang` chi thay nhap nguyen lieu, nha cung cap, nguyen lieu

## 3. SalesForm
- [ ] Load duoc danh sach san pham
- [ ] Tao hoa don bang `sp_ThemHoaDon`
- [ ] Lay duoc `MaHD`
- [ ] Them chi tiet hoa don bang `sp_ThemChiTietHoaDon`
- [ ] Tinh tong tien bang `fn_TinhTongTienHoaDon`
- [ ] `NVNhapHang` khong duoc truy cap

## 4. PurchaseForm
- [ ] Load duoc nguyen lieu
- [ ] Load duoc nha cung cap
- [ ] Tao phieu nhap bang `sp_ThemPhieuNhap`
- [ ] Lay duoc `MaPN`
- [ ] Them chi tiet phieu nhap bang `sp_ThemChiTietPhieuNhap`
- [ ] Tinh tong tien bang `fn_TinhTongTienPhieuNhap`
- [ ] `NV_BanHang` khong duoc truy cap

## 5. ReportForm
- [ ] `Admin` xem duoc bao cao
- [ ] `QuanLy` xem duoc bao cao
- [ ] Goi `sp_TinhDoanhThu_ChiPhi_LoiNhuan`
- [ ] Hien thi doanh thu, chi phi, loi nhuan, phan tram loi nhuan, tong ket
- [ ] `NV_BanHang` khong duoc truy cap
- [ ] `NV_NhapHang` khong duoc truy cap

## 6. ProductForm
- [ ] Load duoc danh sach san pham
- [ ] Them san pham bang `sp_ThemSanPham`
- [ ] Cap nhat gia bang `sp_CapNhatDonGiaSanPham`
- [ ] Xem top ban chay bang `sp_TopSanPhamBanNhieuNhat`
- [ ] Xem doanh thu san pham bang `sp_ThongKeDoanhThuTungSanPham`
- [ ] `NV_BanHang` chi duoc xem
- [ ] `NV_NhapHang` khong duoc truy cap

## 7. SupplierForm
- [ ] Load duoc danh sach nha cung cap
- [ ] Tim kiem bang `sp_TraCuuNhaCungCap`
- [ ] Them bang `sp_ThemNhaCungCap`
- [ ] Cap nhat bang `sp_CapNhatNhaCungCap`
- [ ] `NV_NhapHang` chi duoc xem va tim kiem
- [ ] `NV_BanHang` khong duoc truy cap

## 8. EmployeeForm
- [ ] Load duoc danh sach nhan vien
- [ ] Tim kiem bang `sp_TraCuuNhanVien`
- [ ] Them bang `sp_ThemNhanVien`
- [ ] Cap nhat bang `sp_CapNhatNhanVien`
- [ ] Tinh doanh thu theo khoang ngay bang `sp_TinhDoanhThuNhanVien_TheoKhoangNgay`
- [ ] `NV_BanHang` khong duoc truy cap
- [ ] `NV_NhapHang` khong duoc truy cap

## 9. MaterialForm
- [ ] Load duoc danh sach nguyen lieu
- [ ] Tim kiem bang `sp_TraCuuNguyenLieu`
- [ ] Them bang `sp_ThemNguyenLieu`
- [ ] Cap nhat gia bang `sp_CapNhatGiaNguyenLieu`
- [ ] Xem lich su nhap bang `sp_LichSuNhapNguyenLieu`
- [ ] Xem nguyen lieu nhap nhieu nhat bang `sp_NguyenLieuNhapNhieuNhat`
- [ ] `NV_NhapHang` chi duoc xem, tim kiem, lich su, thong ke
- [ ] `NV_BanHang` khong duoc truy cap

## 10. Loi nhap lieu va loi quyen
- [ ] Bo trong truong bat buoc thi hien thong bao
- [ ] Nhap sai dinh dang so/dien thoai/phan tram thi hien thong bao
- [ ] Goi procedure khi thieu quyen thi hien thong bao loi quyen
- [ ] Khong truy cap duoc form trai quyen khi mo truc tiep
