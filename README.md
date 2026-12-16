# LT.NET_Project_cuoi_khoa
<div align="center">
  <img src="https://raw.githubusercontent.com/ltrunghieu1214-design/LT.NET_Project_cuoi_khoa/main/logo.png/[TEN_FILE_ANH_CUA_BAN]" alt="Dokki EPU Logo" width="680" />
  <h1>🍲 DOKKI EPU - HỆ THỐNG QUẢN LÝ NHÀ HÀNG BUFFET</h1>
  <p>
    <strong>Đồ án cuối khóa môn Lập trình .NET — Ứng dụng Desktop quản lý toàn diện quy trình vận hành nhà hàng</strong>
  </p>

  <p>
    <img src="https://img.shields.io/badge/.NET-8.0%20%7C%20WinForms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET" />
    <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#" />
    <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
    <img src="https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white" alt="Visual Studio" />
  </p>

  <p>
    <a href="#-tổng-quan-dự-án">Tổng quan</a> •
    <a href="#-tính-năng-nổi-bật">Tính năng</a> •
    <a href="#-kiến-trúc-thư-mục">Cấu trúc dự án</a> •
    <a href="#-thành-viên-phát-triển">Thành viên</a> •
    <a href="#-hướng-dẫn-cài-đặt">Cài đặt</a>
  </p>

</div>

---

## 📖 Tổng quan dự án

**Dokki EPU** là phần mềm quản lý nhà hàng Buffet được xây dựng trên nền tảng **C# Windows Forms** kết hợp hệ quản trị cơ sở dữ liệu **SQL Server**. Hệ thống số hóa toàn bộ nghiệp vụ từ khâu quản trị nhân sự, thiết lập thực đơn, đặt bàn trước cho tới gọi món tại bàn, in hóa đơn thanh toán khổ K80 và thống kê doanh thu trực quan.

---

## ✨ Tính năng nổi bật

* 🔐 **Quản lý hệ thống & Phân quyền:** Đăng nhập bảo mật, phân quyền chi tiết theo vai trò (Quản lý / Thu ngân / Phục vụ), quản lý hồ sơ nhân viên và tài khoản truy cập.
* 🍜 **Quản lý thực đơn & Đặt bàn:** Thêm/sửa/xóa danh mục món ăn, quản lý thực đơn, theo dõi trạng thái bàn trống/đang phục vụ và tiếp nhận đặt bàn trước.
* 🧾 **Bán hàng & Thanh toán POS:** Giao diện gọi món tại bàn trực quan, thêm ghi chú món nhanh, tính tiền tự động và xuất hóa đơn thanh toán chuẩn khổ K80.
* 📊 **Dashboard & Thống kê doanh thu:** Biểu đồ tổng quan tình hình kinh doanh, báo cáo doanh thu theo ngày/tháng và hiệu suất phục vụ.

---

## 🗂️ Kiến trúc thư mục

Dự án được tổ chức khoa học theo từng phân hệ nghiệp vụ của các thành viên trong nhóm, tách biệt với các lớp lõi dùng chung:

```text
Phan_mem_quan_li_nha_hang_dokki/
├── 📁 Hieu - Quan li he thong/              # Phân hệ Quản trị hệ thống & Nhân sự
│   ├── FrmDangNhap.cs                      # Đăng nhập & xác thực người dùng
│   ├── FrmNhanVien.cs                      # Quản lý thông tin nhân viên
│   ├── FrmTaiKhoan.cs                      # Quản lý tài khoản đăng nhập
│   ├── Phan_Quyen.cs                       # Xử lý phân quyền chức năng
│   └── Database_QL_He_Thong.sql            # Script khởi tạo CSDL hệ thống
│
├── 📁 Bao - Quan li thuc don va dat ban/    # Phân hệ Thực đơn & Đặt bàn
│   ├── FormQuanLyDanhMucMonAn.cs           # Quản lý danh mục món ăn
│   ├── FormQuanLyMonAn.cs                  # Quản lý danh sách món ăn
│   ├── FormThemDanhMuc.cs / FormThemMonAn.cs
│   ├── FormQuanLyBanAnVaDatBan.cs          # Sơ đồ bàn ăn & quản lý đặt bàn
│   └── FormThemBanAn.cs / FormThemDatBan.cs
│
├── 📁 Binh - Quan li ban hang/              # Phân hệ Nghiệp vụ Bán hàng & Thống kê
│   ├── FormGoiMon.cs                       # Gọi món tại bàn (Order)
│   ├── FormGhiChuNhanh.cs                  # Ghi chú yêu cầu món ăn
│   ├── FormHoaDon.cs                       # Quản lý & tra cứu hóa đơn
│   ├── FormThanhToan.cs                    # Thanh toán & xuất bill K80
│   └── FormThongKeDoanhThu.cs              # Báo cáo thống kê doanh thu
│
├── 📄 Program.cs                           # Điểm khởi chạy chính của ứng dụng
├── 📄 FormMain.cs                          # Giao diện điều hướng trung tâm
├── 📄 FormUi.cs                            # Thư viện tùy chỉnh giao diện (UI Helper)
├── 📄 DashboardView.cs & DashboardModels.cs # Màn hình tổng quan Dashboard
└── 📄 DataProvider.cs & DatabaseHelper.cs  # Tầng kết nối & truy vấn SQL Server
👥 Thành viên phát triểnSTTThành viênGitHubPhân hệ phụ trách01Lê Trung Hiếu@ltrunghieu1214-designQuản lý hệ thống, Đăng nhập, Nhân viên & Phân quyền02Phạm Gia Bảo@404-syntaxQuản lý thực đơn, Danh mục món ăn, Đặt bàn & Giao diện UI03Bùi Thanh Bình—Quản lý bán hàng, Gọi món, Hóa đơn K80 & Thống kê doanh thu🖼️ Giao diện minh họa💡 Mẹo: Sau khi tạo file README.md trên GitHub, bạn chỉ cần mở chế độ Edit và kéo thả ảnh chụp màn hình ứng dụng vào khu vực này để tự động hiển thị.Màn hình Đăng nhập & Tổng quanQuản lý Thực đơn & Bàn ănGọi món & Thanh toán Bill K80(Chèn ảnh Dashboard)(Chèn ảnh Thực đơn)(Chèn ảnh Hóa đơn)🚀 Hướng dẫn cài đặt1. Yêu cầu môi trườngVisual Studio 2022 / 2026 (cài đặt workload .NET desktop development).SQL Server (SQL Server Express, Developer hoặc LocalDB).2. Các bước chạy dự ánClone repository về máy:Bashgit clone [https://github.com/ltrunghieu1214-design/LT.NET_Project_cuoi_khoa.git](https://github.com/ltrunghieu1214-design/LT.NET_Project_cuoi_khoa.git)
Khởi tạo cơ sở dữ liệu:Mở SQL Server Management Studio (SSMS) hoặc Visual Studio SQL Server Object Explorer.Chạy file script SQL trong thư mục Hieu - Quan li he thong để tạo bảng và dữ liệu mẫu.Kiểm tra chuỗi kết nối (ConnectionString) trong DatabaseHelper.cs / DataProvider.cs cho khớp với tên SQL Server trên máy của bạn.Biên dịch và khởi chạy:Mở file solution trong thư mục Phan_mem_quan_li_nha_hang_dokki.Nhấn Ctrl + Shift + B để Build Solution và nhấn F5 để chạy chương trình.
