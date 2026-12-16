-- Cap nhat schema va cac thu tuc POS trong DokkiRestaurant.
-- Khong chay QLThucDonVaBan.sql de cap nhat database dang co vi script do tao lai cac bang.
USE master;
GO

IF DB_ID(N'DokkiRestaurant') IS NULL
	THROW 51020, N'Khong tim thay database DokkiRestaurant. Hay tao database truoc.', 1;
GO

-- 1. Cap nhat schema va cac thu tuc POS trong DokkiRestaurant.
USE DokkiRestaurant;
GO

SET XACT_ABORT ON;
BEGIN TRY
	BEGIN TRANSACTION;

	IF COL_LENGTH('dbo.HoaDon', 'SoBan') IS NULL
		ALTER TABLE dbo.HoaDon ADD SoBan INT NULL;
	IF COL_LENGTH('dbo.HoaDon', 'GioVao') IS NULL
		ALTER TABLE dbo.HoaDon ADD GioVao NVARCHAR(10) NULL;
	IF COL_LENGTH('dbo.HoaDon', 'GioRa') IS NULL
		ALTER TABLE dbo.HoaDon ADD GioRa NVARCHAR(10) NULL;
	IF COL_LENGTH('dbo.HoaDon', 'TamTinh') IS NULL
		ALTER TABLE dbo.HoaDon ADD TamTinh DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TamTinh DEFAULT (0) WITH VALUES;
	IF COL_LENGTH('dbo.HoaDon', 'GiamGia') IS NULL
		ALTER TABLE dbo.HoaDon ADD GiamGia DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT (0) WITH VALUES;
	IF COL_LENGTH('dbo.HoaDon', 'PhanTramVAT') IS NULL
		ALTER TABLE dbo.HoaDon ADD PhanTramVAT DECIMAL(5,2) NOT NULL CONSTRAINT DF_HoaDon_PhanTramVAT DEFAULT (8) WITH VALUES;
	IF COL_LENGTH('dbo.HoaDon', 'TienVAT') IS NULL
		ALTER TABLE dbo.HoaDon ADD TienVAT DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienVAT DEFAULT (0) WITH VALUES;
	IF COL_LENGTH('dbo.HoaDon', 'PhuongThucTT') IS NULL
		ALTER TABLE dbo.HoaDon ADD PhuongThucTT NVARCHAR(50) NULL;
	IF COL_LENGTH('dbo.HoaDon', 'ThuNgan') IS NULL
		ALTER TABLE dbo.HoaDon ADD ThuNgan NVARCHAR(100) NULL;
	IF COL_LENGTH('dbo.HoaDonChiTiet', 'GhiChu') IS NULL
		ALTER TABLE dbo.HoaDonChiTiet ADD GhiChu NVARCHAR(500) NULL;

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
	THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LayHoaDonTheoBan
	@SoBan INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP (1) MaHoaDon, GioVao, TenKhach, TamTinh, TienVAT, TongTien, PhanTramVAT
	FROM dbo.HoaDon
	WHERE SoBan = @SoBan AND TrangThai = N'Chưa thanh toán'
	ORDER BY NgayThanhToan DESC, MaHoaDon DESC;

	SELECT ct.MaMon, ct.TenMon, ct.SoLuong, ct.DonGia, ct.ThanhTien, ISNULL(ct.GhiChu, N'') AS GhiChu
	FROM dbo.HoaDonChiTiet AS ct
	INNER JOIN dbo.HoaDon AS hd ON hd.MaHoaDon = ct.MaHoaDon
	WHERE hd.SoBan = @SoBan AND hd.TrangThai = N'Chưa thanh toán'
	ORDER BY ct.ID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_OrderMon
	@SoBan INT,
	@MaMon NVARCHAR(10),
	@SoLuong INT,
	@GhiChu NVARCHAR(500) = N'',
	@ThuNgan NVARCHAR(100) = N''
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	DECLARE @MaHD NVARCHAR(10), @TenBan NVARCHAR(20), @TenMon NVARCHAR(150), @DonGia DECIMAL(18,0), @TrangThaiMon NVARCHAR(50);
	BEGIN TRY
		BEGIN TRANSACTION;

		SELECT @TenBan = TenBan FROM dbo.BanAn WITH (UPDLOCK, HOLDLOCK) WHERE SoBan = @SoBan;
		IF @TenBan IS NULL THROW 51001, N'Không tìm thấy bàn ăn.', 1;

		SELECT TOP (1) @MaHD = MaHoaDon
		FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)
		WHERE SoBan = @SoBan AND TrangThai = N'Chưa thanh toán'
		ORDER BY MaHoaDon DESC;

		IF @MaHD IS NULL
		BEGIN
			DECLARE @NextNumber INT;
			SELECT @NextNumber = ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaHoaDon, 3, 8))), 1086) + 1
			FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK);
			SET @MaHD = N'HD' + CONVERT(NVARCHAR(8), @NextNumber);

			INSERT INTO dbo.HoaDon
				(MaHoaDon, GioThanhToan, NgayThanhToan, TenBan, TenKhach, TongTien, TrangThai, SoBan, GioVao, TamTinh, GiamGia, PhanTramVAT, TienVAT, ThuNgan)
			VALUES
				(@MaHD, CONVERT(NVARCHAR(5), GETDATE(), 108), GETDATE(), @TenBan, N'Khách lẻ', 0, N'Chưa thanh toán', @SoBan, CONVERT(NVARCHAR(5), GETDATE(), 108), 0, 0, 8, 0, @ThuNgan);
		END;

		IF @SoLuong = 0
		BEGIN
			UPDATE dbo.HoaDonChiTiet SET GhiChu = NULLIF(@GhiChu, N'') WHERE MaHoaDon = @MaHD AND MaMon = @MaMon;
		END
		ELSE
		BEGIN
			SELECT @TenMon = TenMon, @DonGia = Gia, @TrangThaiMon = TrangThai
			FROM dbo.MonAn WHERE MaMon = @MaMon;
			IF @TenMon IS NULL OR @TrangThaiMon <> N'Đang bán'
				THROW 51002, N'Món ăn không tồn tại hoặc đang tạm hết.', 1;

			IF EXISTS (SELECT 1 FROM dbo.HoaDonChiTiet WITH (UPDLOCK, HOLDLOCK) WHERE MaHoaDon = @MaHD AND MaMon = @MaMon)
			BEGIN
				UPDATE dbo.HoaDonChiTiet
				SET SoLuong = SoLuong + @SoLuong, GhiChu = NULLIF(@GhiChu, N'')
				WHERE MaHoaDon = @MaHD AND MaMon = @MaMon;
				DELETE FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD AND MaMon = @MaMon AND SoLuong <= 0;
			END
			ELSE IF @SoLuong > 0
			BEGIN
				INSERT INTO dbo.HoaDonChiTiet (MaHoaDon, MaMon, TenMon, DonGia, SoLuong, GhiChu)
				VALUES (@MaHD, @MaMon, @TenMon, @DonGia, @SoLuong, NULLIF(@GhiChu, N''));
			END;
		END;

		DECLARE @TamTinh DECIMAL(18,0) = (SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD);
		UPDATE dbo.HoaDon
		SET TamTinh = @TamTinh,
			TienVAT = ROUND(@TamTinh * PhanTramVAT / 100, 0),
			TongTien = @TamTinh + ROUND(@TamTinh * PhanTramVAT / 100, 0),
			ThuNgan = NULLIF(@ThuNgan, N'')
		WHERE MaHoaDon = @MaHD;

		UPDATE dbo.BanAn SET TrangThai = N'Đang phục vụ' WHERE SoBan = @SoBan;
		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
		THROW;
	END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThanhToanHoaDon
	@MaHD NVARCHAR(10),
	@SoBan INT,
	@TenKhach NVARCHAR(100),
	@TamTinh DECIMAL(18,0),
	@GiamGia DECIMAL(18,0),
	@PhanTramVAT DECIMAL(5,2),
	@TienVAT DECIMAL(18,0),
	@TongTien DECIMAL(18,0),
	@PhuongThucTT NVARCHAR(50),
	@ThuNgan NVARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRY
		BEGIN TRANSACTION;
		UPDATE dbo.HoaDon
		SET TenKhach = @TenKhach,
			TamTinh = @TamTinh,
			GiamGia = @GiamGia,
			PhanTramVAT = @PhanTramVAT,
			TienVAT = @TienVAT,
			TongTien = @TongTien,
			TrangThai = N'Đã thanh toán',
			PhuongThucTT = @PhuongThucTT,
			ThuNgan = @ThuNgan,
			NgayThanhToan = GETDATE(),
			GioThanhToan = CONVERT(NVARCHAR(5), GETDATE(), 108),
			GioRa = CONVERT(NVARCHAR(5), GETDATE(), 108)
		WHERE MaHoaDon = @MaHD AND SoBan = @SoBan AND TrangThai = N'Chưa thanh toán';

		IF @@ROWCOUNT = 0 THROW 51003, N'Hóa đơn không tồn tại hoặc đã được thanh toán.', 1;
		UPDATE dbo.BanAn SET TrangThai = N'Trống' WHERE SoBan = @SoBan;
		INSERT INTO dbo.NhatKyHoatDong (NoiDung)
		VALUES (N'[' + @ThuNgan + N'] Thanh toán hóa đơn ' + @MaHD + N' (' + @PhuongThucTT + N'): ' + CONVERT(NVARCHAR(30), @TongTien));
		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
		THROW;
	END CATCH;
END;
GO

