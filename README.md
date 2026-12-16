<div align="center">

  <!-- KÉO THẢ ẢNH LOGO TỪ MÁY TÍNH VÀO DÒNG TRỐNG NGAY DƯỚI ĐÂY -->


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
    <a href="#tong-quan">Tổng quan</a> •
    <a href="#tinh-nang">Tính năng</a> •
    <a href="#cau-truc">Cấu trúc dự án</a> •
    <a href="#thanh-vien">Thành viên</a> •
    <a href="#cai-dat">Cài đặt</a>
  </p>

</div>

<hr />

<h2 id="tong-quan">📖 Tổng quan dự án</h2>

<p>
  <strong>Dokki EPU</strong> là phần mềm quản lý nhà hàng Buffet được xây dựng trên nền tảng <strong>C# Windows Forms</strong> kết hợp hệ quản trị cơ sở dữ liệu <strong>SQL Server</strong>. Hệ thống số hóa toàn bộ nghiệp vụ từ khâu quản trị nhân sự, thiết lập thực đơn, đặt bàn trước cho tới gọi món tại bàn, in hóa đơn thanh toán khổ K80 và thống kê doanh thu trực quan.
</p>

<hr />

<h2 id="tinh-nang">✨ Tính năng nổi bật</h2>

<ul>
  <li>🔐 <strong>Quản lý hệ thống & Phân quyền:</strong> Đăng nhập bảo mật, phân quyền chi tiết theo vai trò (Quản lý / Thu ngân / Phục vụ), quản lý hồ sơ nhân viên và tài khoản truy cập.</li>
  <li>🍜 <strong>Quản lý thực đơn & Đặt bàn:</strong> Thêm/sửa/xóa danh mục món ăn, quản lý thực đơn, theo dõi trạng thái bàn trống/đang phục vụ và tiếp nhận đặt bàn trước.</li>
  <li>🧾 <strong>Bán hàng & Thanh toán POS:</strong> Giao diện gọi món tại bàn trực quan, thêm ghi chú món nhanh, tính tiền tự động và xuất hóa đơn thanh toán chuẩn khổ K80.</li>
  <li>📊 <strong>Dashboard & Thống kê doanh thu:</strong> Biểu đồ tổng quan tình hình kinh doanh, báo cáo doanh thu theo ngày/tháng và hiệu suất phục vụ.</li>
</ul>

<hr />

<h2 id="cau-truc">🗂️ Kiến trúc thư mục</h2>

<p>Dự án được tổ chức khoa học theo từng phân hệ nghiệp vụ của các thành viên trong nhóm, tách biệt với các lớp lõi dùng chung:</p>

<pre><code>Phan_mem_quan_li_nha_hang_dokki/
├── 📁 Hieu - Quan li he thong/              # Phân hệ Quản trị hệ thống &amp; Nhân sự
│   ├── FrmDangNhap.cs                      # Đăng nhập &amp; xác thực người dùng
│   ├── FrmNhanVien.cs                      # Quản lý thông tin nhân viên
│   ├── FrmTaiKhoan.cs                      # Quản lý tài khoản đăng nhập
│   ├── Phan_Quyen.cs                       # Xử lý phân quyền chức năng
│   └── Database_QL_He_Thong.sql            # Script khởi tạo CSDL hệ thống
│
├── 📁 Bao - Quan li thuc don va dat ban/    # Phân hệ Thực đơn &amp; Đặt bàn
│   ├── FormQuanLyDanhMucMonAn.cs           # Quản lý danh mục món ăn
│   ├── FormQuanLyMonAn.cs                  # Quản lý danh sách món ăn
│   ├── FormThemDanhMuc.cs / FormThemMonAn.cs
│   ├── FormQuanLyBanAnVaDatBan.cs          # Sơ đồ bàn ăn &amp; quản lý đặt bàn
│   └── FormThemBanAn.cs / FormThemDatBan.cs
│
├── 📁 Binh - Quan li ban hang/              # Phân hệ Nghiệp vụ Bán hàng &amp; Thống kê
│   ├── FormGoiMon.cs                       # Gọi món tại bàn (Order)
│   ├── FormGhiChuNhanh.cs                  # Ghi chú yêu cầu món ăn
│   ├── FormHoaDon.cs                       # Quản lý &amp; tra cứu hóa đơn
│   ├── FormThanhToan.cs                    # Thanh toán &amp; xuất bill K80
│   └── FormThongKeDoanhThu.cs              # Báo cáo thống kê doanh thu
│
├── 📄 Program.cs                           # Điểm khởi chạy chính của ứng dụng
├── 📄 FormMain.cs                          # Giao diện điều hướng trung tâm
├── 📄 FormUi.cs                            # Thư viện tùy chỉnh giao diện (UI Helper)
├── 📄 DashboardView.cs &amp; DashboardModels.cs # Màn hình tổng quan Dashboard
└── 📄 DataProvider.cs &amp; DatabaseHelper.cs  # Tầng kết nối &amp; truy vấn SQL Server</code></pre>

<hr />

<h2 id="thanh-vien">👥 Thành viên phát triển</h2>

<table>
  <thead>
    <tr>
      <th align="center">STT</th>
      <th align="left">Thành viên</th>
      <th align="left">GitHub</th>
      <th align="left">Phân hệ phụ trách</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center"><strong>01</strong></td>
      <td><strong>Lê Trung Hiếu</strong></td>
      <td><a href="https://github.com/ltrunghieu1214-design">@ltrunghieu1214-design</a></td>
      <td>Quản lý hệ thống, Đăng nhập, Nhân viên &amp; Phân quyền</td>
    </tr>
    <tr>
      <td align="center"><strong>02</strong></td>
      <td><strong>Phạm Gia Bảo</strong></td>
      <td><a href="https://github.com/404-syntax">@404-syntax</a></td>
      <td>Quản lý thực đơn, Danh mục món ăn, Đặt bàn &amp; Giao diện UI</td>
    </tr>
    <tr>
      <td align="center"><strong>03</strong></td>
      <td><strong>Bùi Thanh Bình</strong></td>
      <td>—</td>
      <td>Quản lý bán hàng, Gọi món, Hóa đơn K80 &amp; Thống kê doanh thu</td>
    </tr>
  </tbody>
</table>

<hr />

<h2>🖼️ Giao diện minh họa</h2>

<table>
  <thead>
    <tr>
      <th align="center">Màn hình Đăng nhập &amp; Tổng quan</th>
      <th align="center">Quản lý Thực đơn &amp; Bàn ăn</th>
      <th align="center">Gọi món &amp; Thanh toán Bill K80</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center"><em>(Kéo thả ảnh Dashboard vào đây)</em></td>
      <td align="center"><em>(Kéo thả ảnh Thực đơn vào đây)</em></td>
      <td align="center"><em>(Kéo thả ảnh Hóa đơn vào đây)</em></td>
    </tr>
  </tbody>
</table>

<hr />

<h2 id="cai-dat">🚀 Hướng dẫn cài đặt</h2>

<h3>1. Yêu cầu môi trường</h3>
<ul>
  <li><strong>Visual Studio 2022 / 2026</strong> (cài đặt workload <em>.NET desktop development</em>).</li>
  <li><strong>SQL Server</strong> (SQL Server Express, Developer hoặc LocalDB).</li>
</ul>

<h3>2. Các bước chạy dự án</h3>
<ol>
  <li>
    <strong>Clone repository về máy:</strong>
    <pre><code>git clone https://github.com/ltrunghieu1214-design/LT.NET_Project_cuoi_khoa.git</code></pre>
  </li>
  <li>
    <strong>Khởi tạo cơ sở dữ liệu:</strong>
    <ul>
      <li>Mở SQL Server Management Studio (SSMS) hoặc Visual Studio SQL Server Object Explorer.</li>
      <li>Chạy file script SQL trong thư mục <code>Hieu - Quan li he thong</code> để tạo bảng và dữ liệu mẫu.</li>
      <li>Kiểm tra chuỗi kết nối (<code>ConnectionString</code>) trong <code>DatabaseHelper.cs</code> / <code>DataProvider.cs</code> cho khớp với tên SQL Server trên máy của bạn.</li>
    </ul>
  </li>
  <li>
    <strong>Biên dịch và khởi chạy:</strong>
    <ul>
      <li>Mở file solution trong thư mục <code>Phan_mem_quan_li_nha_hang_dokki</code>.</li>
      <li>Nhấn <strong>Ctrl + Shift + B</strong> để Build Solution và nhấn <strong>F5</strong> để chạy chương trình.</li>
    </ul>
  </li>
</ol>

<hr />

<div align="center">
  <sub>Được phát triển bởi Nhóm Đồ án .NET — Trường Đại học Điện lực (EPU) © 2026</sub>
</div>
