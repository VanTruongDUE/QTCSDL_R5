USE QL_TASOHA;
GO

/* =========================================================
   PHASE 5C - Stored procedures for Web Dashboard analytics
   ========================================================= */

CREATE OR ALTER PROC dbo.sp_Dashboard_DoanhThuChiPhiTheoNgay
    @TuNgay DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF @TuNgay IS NULL OR @DenNgay IS NULL
    BEGIN
        RAISERROR(N'Từ ngày và đến ngày không được để trống.', 16, 1);
        RETURN;
    END

    IF @TuNgay > @DenNgay
    BEGIN
        RAISERROR(N'Từ ngày không được lớn hơn đến ngày.', 16, 1);
        RETURN;
    END

    ;WITH Dates AS
    (
        SELECT @TuNgay AS Ngay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay)
        FROM Dates
        WHERE Ngay < @DenNgay
    ),
    DoanhThu AS
    (
        SELECT 
            NgayBan AS Ngay,
            SUM(TongTien) AS DoanhThu
        FROM dbo.HOADON
        WHERE NgayBan BETWEEN @TuNgay AND @DenNgay
        GROUP BY NgayBan
    ),
    ChiPhi AS
    (
        SELECT 
            NgayNhap AS Ngay,
            SUM(TongTien) AS ChiPhi
        FROM dbo.PHIEUNHAP
        WHERE NgayNhap BETWEEN @TuNgay AND @DenNgay
        GROUP BY NgayNhap
    )
    SELECT 
        d.Ngay,
        ISNULL(dt.DoanhThu, 0) AS DoanhThu,
        ISNULL(cp.ChiPhi, 0) AS ChiPhi,
        ISNULL(dt.DoanhThu, 0) - ISNULL(cp.ChiPhi, 0) AS LoiNhuan
    FROM Dates d
    LEFT JOIN DoanhThu dt ON d.Ngay = dt.Ngay
    LEFT JOIN ChiPhi cp ON d.Ngay = cp.Ngay
    ORDER BY d.Ngay
    OPTION (MAXRECURSION 0);
END;
GO

CREATE OR ALTER PROC dbo.sp_Dashboard_TopSanPham
    @TopN INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @TopN IS NULL OR @TopN <= 0
    BEGIN
        SET @TopN = 5;
    END

    SELECT TOP (@TopN)
        sp.MaSP,
        sp.TenSP,
        ISNULL(SUM(ct.SoLuong), 0) AS TongSoLuong,
        ISNULL(SUM(ct.ThanhTien), 0) AS DoanhThu
    FROM dbo.SANPHAM sp
    LEFT JOIN dbo.CHITIETHOADON ct
        ON sp.MaSP = ct.MaSP
    GROUP BY 
        sp.MaSP,
        sp.TenSP
    ORDER BY TongSoLuong DESC;
END;
GO

CREATE OR ALTER PROC dbo.sp_Dashboard_HoaDonGanDay
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 10
        hd.MaHD,
        hd.NgayBan,
        hd.TongTien,
        hd.PTThanhToan,
        hd.ChietKhau,
        hd.MaNV
    FROM dbo.HOADON hd
    ORDER BY hd.NgayBan DESC, hd.MaHD DESC;
END;
GO

GRANT EXECUTE ON dbo.sp_Dashboard_DoanhThuChiPhiTheoNgay TO role_Admin_Tasoha;
GRANT EXECUTE ON dbo.sp_Dashboard_TopSanPham TO role_Admin_Tasoha;
GRANT EXECUTE ON dbo.sp_Dashboard_HoaDonGanDay TO role_Admin_Tasoha;

GRANT EXECUTE ON dbo.sp_Dashboard_DoanhThuChiPhiTheoNgay TO role_QuanLy_Tasoha;
GRANT EXECUTE ON dbo.sp_Dashboard_TopSanPham TO role_QuanLy_Tasoha;
GRANT EXECUTE ON dbo.sp_Dashboard_HoaDonGanDay TO role_QuanLy_Tasoha;
GO
