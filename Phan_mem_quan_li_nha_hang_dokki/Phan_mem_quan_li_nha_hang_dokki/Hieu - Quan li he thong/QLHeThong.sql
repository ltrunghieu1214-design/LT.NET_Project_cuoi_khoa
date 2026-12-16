-- Tao/cap nhat cac tai khoan trong database QLHeThong.
-- Database va bang dbo.TaiKhoan phai duoc tao truoc.
USE master;
GO

IF DB_ID(N'QLHeThong') IS NULL
    THROW 51021, N'Khong tim thay database QLHeThong. Hay tao database he thong truoc.', 1;
GO

USE QLHeThong;
GO

SET XACT_ABORT ON;
BEGIN TRY
	BEGIN TRANSACTION;

	IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'admin')
		UPDATE dbo.TaiKhoan
		SET MatKhau = N'123456', Quyen = N'Admin', TrangThai = 1
		WHERE TenDangNhap = N'admin';
	ELSE
		INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, TrangThai)
		VALUES (N'admin', N'123456', N'Admin', 1);

	IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'bao')
		UPDATE dbo.TaiKhoan
		SET MatKhau = N'123456', Quyen = N'Nhân viên', TrangThai = 1
		WHERE TenDangNhap = N'bao';
	ELSE
		INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, TrangThai)
		VALUES (N'bao', N'123456', N'Nhân viên', 1);

	IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'binh')
		UPDATE dbo.TaiKhoan
		SET MatKhau = N'123456', Quyen = N'Nhân viên', TrangThai = 1
		WHERE TenDangNhap = N'binh';
	ELSE
		INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, Quyen, TrangThai)
		VALUES (N'binh', N'123456', N'Nhân viên', 1);

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
	THROW;
END CATCH;
GO