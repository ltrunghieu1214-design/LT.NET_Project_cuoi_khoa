<div align="center">

  <img src="https://raw.githubusercontent.com/ltrunghieu1214-design/LT.NET_Project_cuoi_khoa/main/logo.png/69f1922c-82ed-4eea-a00c-a4154e494e3c.webp" alt="Dokki EPU Logo" width="480" />

  <h1>Đồ án môn học: Phần mềm Quản lý Nhà hàng Dokki</h1>
  <p>Bài tập lớn / Đồ án cuối khóa môn Lập trình .NET — Nhóm sinh viên lớp D19QTANM1, Trường Đại học Điện lực (EPU).</p>

</div>

<hr />

<h2 id="tong-quan">1. Giới thiệu đề tài</h2>

<p>
  Ứng dụng Desktop hỗ trợ quản lý hoạt động bán hàng và vận hành tại nhà hàng buffet Dokki, xây dựng bằng ngôn ngữ <strong>C# (Windows Forms)</strong> kết hợp cơ sở dữ liệu <strong>SQL Server</strong>.
</p>

<h2 id="tinh-nang">2. Các chức năng chính</h2>

<ul>
  <li><strong>Quản lý hệ thống:</strong> Đăng nhập, phân quyền theo chức năng (Quản lý / Nhân viên), quản lý thông tin nhân viên và tài khoản người dùng.</li>
  <li><strong>Quản lý thực đơn và đặt bàn:</strong> Thêm, sửa, xóa danh mục món ăn và thực đơn; cập nhật trạng thái bàn ăn và thông tin khách đặt bàn.</li>
  <li><strong>Quản lý bán hàng:</strong> Gọi món tại bàn, thêm ghi chú món, tính tiền, lưu hóa đơn, in bill khổ K80 và thống kê doanh thu.</li>
</ul>

<h2 id="cau-truc">3. Cấu trúc thư mục dự án</h2>

<p>Mã nguồn trong thư mục <code>Phan_mem_quan_li_nha_hang_dokki</code> được chia theo phần việc của từng thành viên:</p>

<pre><code>Phan_mem_quan_li_nha_hang_dokki/
├── Hieu - Quan li he thong/              # Form đăng nhập, nhân viên, tài khoản, phân quyền &amp; file SQL
├── Bao - Quan li thuc don va dat ban/    # Form quản lý món ăn, danh mục món ăn, bàn ăn &amp; đặt bàn
├── Binh - Quan li ban hang/              # Form gọi món, ghi chú, thanh toán hóa đơn &amp; thống kê doanh thu
├── Program.cs                            # Điểm chạy chính của chương trình
├── FormMain.cs                           # Form giao diện chính điều hướng các chức năng
├── FormUi.cs                             # Thiết lập giao diện dùng chung
├── DashboardView.cs &amp; DashboardModels.cs # Màn hình thống kê tổng quan
└── DataProvider.cs &amp; DatabaseHelper.cs   # Lớp kết nối và truy vấn SQL Server</code></pre>

<h2 id="thanh-vien">4. Phân công thành viên nhóm</h2>

<table>
  <thead>
    <tr>
      <th align="center">STT</th>
      <th align="left">Họ và tên</th>
      <th align="left">Tài khoản GitHub</th>
      <th align="left">Phần việc phụ trách</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center">1</td>
      <td>Lê Trung Hiếu</td>
      <td><a href="https://github.com/ltrunghieu1214-design">ltrunghieu1214-design</a></td>
      <td>Quản lý hệ thống (Đăng nhập, Nhân viên, Tài khoản, Phân quyền)</td>
    </tr>
    <tr>
      <td align="center">2</td>
      <td>Phạm Gia Bảo</td>
      <td><a href="https://github.com/404-syntax">404-syntax</a></td>
      <td>Quản lý thực đơn, Danh mục món ăn, Đặt bàn và Giao diện chung</td>
    </tr>
    <tr>
      <td align="center">3</td>
      <td>Bùi Thanh Bình</td>
      <td>—</td>
      <td>Quản lý bán hàng (Gọi món, Thanh toán, Hóa đơn, Thống kê doanh thu)</td>
    </tr>
  </tbody>
</table>

<h2 id="cai-dat">5. Hướng dẫn cài đặt và chạy thử</h2>

<ol>
  <li><strong>Môi trường yêu cầu:</strong> Visual Studio 2022 trở lên (có cài .NET Desktop Development) và SQL Server (LocalDB hoặc SQL Server Express).</li>
  <li><strong>Tải mã nguồn:</strong>
    <pre><code>git clone https://github.com/ltrunghieu1214-design/LT.NET_Project_cuoi_khoa.git</code></pre>
  </li>
  <li><strong>Cài đặt cơ sở dữ liệu:</strong> Mở SQL Server Management Studio (SSMS), chạy file script SQL trong thư mục <code>Hieu - Quan li he thong</code>, sau đó kiểm tra lại chuỗi kết nối trong <code>DatabaseHelper.cs</code> / <code>DataProvider.cs</code> cho khớp với tên Server trên máy.</li>
  <li><strong>Chạy chương trình:</strong> Mở solution trong thư mục <code>Phan_mem_quan_li_nha_hang_dokki</code> bằng Visual Studio, nhấn <strong>Ctrl + Shift + B</strong> để build và nhấn <strong>F5</strong> để chạy.</li>
</ol>
<div align="center">
  <sub>Được phát triển bởi Nhóm Đồ án .NET — Trường Đại học Điện lực (EPU) © 2026</sub>
</div>
