# Xây dựng hệ thống quản lý vật tư xây dựng (QLVLXD)

**Đồ án học phần Lập trình .NET – Nhóm 18**

Trường Đại học Điện lực – Khoa Điện toán và Công nghệ số Năng lượng  
Ngành: Công nghệ phần mềm | Lớp: D19CNPM5  
Giảng viên hướng dẫn: ThS. Cấn Đức Điệp

## 1. Thông tin nhóm và đề tài

### 1.1. Thành viên thực hiện

| STT | Họ và tên |
| --- | --- |
| 1 | Đỗ Xuân Nhất |
| 2 | Vũ Đức Thanh |
| 3 | Nguyễn Nhật Hoàng |

### 1.2. Phân công theo nghiệp vụ

Báo cáo đồ án tập trung hiện thực hóa, thiết kế giao diện và cài đặt ba Use Case chính. Bảng dưới đây là **phân công dự kiến theo phần trình bày nghiệp vụ**, cần được các thành viên xác nhận trước khi nộp chính thức.

| Thành viên | Use Case trọng tâm | Nội dung trình bày |
| --- | --- | --- |
| Đỗ Xuân Nhất | UC07 – Bán hàng và lập hóa đơn | Chọn khách hàng, thêm vật tư vào hóa đơn, kiểm tra tồn kho, thanh toán và cập nhật kho. |
| Vũ Đức Thanh | UC08 – Nhập hàng vào kho | Chọn nhà cung cấp, lập phiếu nhập, tính tổng tiền nhập và cập nhật số lượng tồn. |
| Nguyễn Nhật Hoàng | UC11 – Quản lý hóa đơn và thu nợ | Tra cứu hóa đơn, theo dõi công nợ, thu thêm tiền và minh họa xuất Excel. |

Các chức năng còn lại thuộc phạm vi chung của hệ thống. Bảng trên không xác định tác giả từng tệp mã nguồn.

### 1.3. Giới thiệu đề tài

QLVLXD là ứng dụng desktop hỗ trợ quản lý cửa hàng vật liệu xây dựng. Hệ thống liên kết dữ liệu bán hàng, nhập hàng, tồn kho và công nợ, thay cho việc ghi chép rời rạc. Phần mềm còn hỗ trợ quản lý danh mục, chấm công, tài khoản và phân quyền sử dụng.

### 1.4. Danh sách Use Case

| Mã | Chức năng | Quyền sử dụng |
| --- | --- | --- |
| UC01 | Đăng nhập hệ thống | AD, NV |
| UC02 | Đổi mật khẩu | AD, NV |
| UC03 | Quản lý khách hàng | AD, NV |
| UC04 | Quản lý nhà cung cấp | AD, NV |
| UC05 | Quản lý loại hàng | AD, NV |
| UC06 | Quản lý hàng hóa | AD, NV |
| UC07 | Bán hàng và lập hóa đơn | AD, NV |
| UC08 | Nhập hàng vào kho | AD, NV |
| UC09 | Xem tồn kho và cảnh báo | AD, NV |
| UC10 | Chấm công | AD, NV |
| UC11 | Quản lý hóa đơn và thu nợ | AD |
| UC12 | Quản lý nhân viên | AD |
| UC13 | Quản lý tài khoản | AD |

AD: Quản trị viên; NV: Nhân viên. Quản trị viên có đầy đủ các quyền của nhân viên và các chức năng quản trị bổ sung.

## 2. Công nghệ và tổ chức mã nguồn

| Thành phần | Công nghệ |
| --- | --- |
| Ngôn ngữ và nền tảng | C# / .NET 8.0 |
| Giao diện | Windows Forms (MDI) |
| Cơ sở dữ liệu | PostgreSQL 13 trở lên |
| Kết nối cơ sở dữ liệu | Npgsql 8.0.3 |
| Xuất Excel | ClosedXML 0.102.2 |
| Công cụ | Visual Studio, Git, GitHub |

Chương trình được tổ chức theo kiến trúc GUI – BLL – DAL, kết hợp các tiện ích dùng chung trong Common. Cơ sở dữ liệu gồm 14 bảng, lưu trữ danh mục, nhân sự, chứng từ nhập/bán, thanh toán và lịch sử kho.

```text
QuanLyVatTuXayDung/
├── BLL/                # Xử lý nghiệp vụ
├── Common/             # Kết nối CSDL và tiện ích
├── DAL/                # Truy xuất dữ liệu
├── Database/
│   └── QLVLXD.sql      # Khởi tạo CSDL và dữ liệu mẫu
├── GUI/                # Các biểu mẫu Windows Forms
├── Screenshots/        # 28 ảnh chạy thử chương trình
├── Program.cs
├── QLVLXD.csproj
├── QLVLXD.slnx
├── .gitignore
└── README.md
```

## 3. Cài đặt và chạy chương trình

1. Cài Visual Studio có workload **.NET desktop development**, .NET 8 SDK và phiên bản Visual Studio hỗ trợ file `.slnx`.
2. Cài PostgreSQL (nhóm đã chạy thử trên PostgreSQL 17) và pgAdmin 4.
3. Trong pgAdmin, tạo database `qlvlxd` với encoding `UTF8` và template `template0`.
4. Mở Query Tool của database `qlvlxd`, mở file [Database/QLVLXD.sql](Database/QLVLXD.sql), nhấn F5 để khởi tạo bảng và dữ liệu mẫu. **Chỉ chạy trên database thử nghiệm:** script xóa các bảng cũ trước khi tạo lại.
5. Mở [Common/Db.cs](Common/Db.cs), sửa chuỗi kết nối tương ứng với PostgreSQL trên máy:

   ```csharp
   public const string ConnectionString =
       "Host=localhost;Port=5432;Database=qlvlxd;Username=postgres;Password=YOUR_PASSWORD";
   ```

   Thay `YOUR_PASSWORD` bằng mật khẩu PostgreSQL cục bộ. Không commit mật khẩu thật lên GitHub.
6. Mở `QLVLXD.slnx` trong Visual Studio, khôi phục các gói NuGet nếu cần và nhấn F5 để chạy.

Tài khoản dùng để thử trên cơ sở dữ liệu mẫu cục bộ:

| Quyền | Tài khoản | Mật khẩu mẫu |
| --- | --- | --- |
| Quản trị | `admin` | `admin123` |
| Nhân viên | `NV02` | `123456` |

Không sử dụng các tài khoản/mật khẩu mẫu này cho hệ thống thực tế.

## 4. Hướng dẫn sử dụng và hình ảnh minh họa

Ba nghiệp vụ trọng tâm được trình bày tại mục 4.3, 4.4 và 4.5; các chức năng hỗ trợ được trình bày ở những mục còn lại.

### 4.1. Đăng nhập (UC01)

Nhập tài khoản và mật khẩu được cấp rồi nhấn **Đăng nhập**. Chương trình kiểm tra thông tin tài khoản và hiển thị giao diện tương ứng với quyền sử dụng.

![Đăng nhập](Screenshots/01-Login.png)

### 4.2. Giao diện quản trị viên

Sau khi đăng nhập bằng tài khoản quản trị, thanh menu hiển thị các nhóm chức năng. Thanh trạng thái bên dưới hiển thị tài khoản, quyền sử dụng và thời gian hiện tại.

![Màn hình quản trị](Screenshots/02-MainAdmin.png)

### 4.3. Bán hàng và lập hóa đơn (UC07)

Chọn khách hàng, hàng hóa và số lượng, sau đó nhấn **Thêm vào hóa đơn**. Chương trình hiển thị đơn giá, số lượng tồn kho và tính tổng tiền.

![Giao diện bán hàng](Screenshots/03-BanHang.png)

Ví dụ: bán 5 khối Cát loại 1 cho Công trình C, đơn giá 300.000 đồng/khối. Tổng tiền là 1.500.000 đồng, khách trả 1.000.000 đồng.

![Thêm hàng vào hóa đơn](Screenshots/03-BanHang-1.png)

Nhấn **Thanh toán và lập HĐ**. Chương trình lập hóa đơn số 1, giảm tồn kho và ghi nhận khoản tiền chưa thanh toán là 500.000 đồng.

![Lập hóa đơn thành công](Screenshots/03-BanHang-2.png)

### 4.4. Nhập hàng vào kho (UC08)

Chọn nhà cung cấp, hàng hóa, số lượng và giá nhập. Nhấn **Thêm vào phiếu** để đưa hàng vào danh sách nhập.

![Giao diện nhập hàng](Screenshots/04-NhapHang.png)

Ví dụ: nhập 10 khối Cát loại 1 từ Công ty VLXD An Phát với giá 250.000 đồng/khối, tổng tiền nhập 2.500.000 đồng.

![Thêm hàng vào phiếu nhập](Screenshots/04-NhapHang-1.png)

Nhấn **Lưu phiếu nhập** để lưu phiếu và cập nhật số lượng tồn kho.

![Lưu phiếu nhập thành công](Screenshots/04-NhapHang-2.png)

### 4.5. Quản lý hóa đơn và thu nợ (UC11)

#### Danh sách và chi tiết hóa đơn

Quản trị viên có thể lọc hóa đơn theo ngày và trạng thái. Chọn một hóa đơn trong bảng để xem chi tiết hàng hóa ở phía dưới.

![Danh sách hóa đơn](Screenshots/05-HoaDon.png)

#### Tổng hợp công nợ

Chuyển sang tab **Công nợ** để xem số tiền còn nợ của từng khách hàng. Trong ví dụ, Công trình C còn nợ 500.000 đồng.

![Danh sách công nợ](Screenshots/05-CongNo.png)

#### Thu tiền

Chọn hóa đơn chưa thanh toán hết, nhấn **Thu tiền**, nhập số tiền thu thêm và xác nhận. Ví dụ: thu thêm 200.000 đồng.

![Nhập số tiền thu](Screenshots/05-ThuTien-1.png)

Sau khi thu tiền, tổng số đã trả là 1.200.000 đồng và công nợ còn lại là 300.000 đồng.

![Kết quả thu tiền](Screenshots/05-ThuTien-2.png)

#### Xuất Excel

Nhấn **Xuất** để lưu danh sách hóa đơn ra file Excel. Có thể mở file vừa xuất để xem lại dữ liệu.

![Xuất dữ liệu Excel](Screenshots/05-XuatExcel.png)

### 4.6. Xem tồn kho và cảnh báo (UC09)

Màn hình kho hiển thị mã hàng, tên hàng, loại hàng, đơn vị, giá bán, số lượng tồn kho và mức cảnh báo. Sau khi bán 5 và nhập thêm 10 khối Cát loại 1, tồn kho từ 20 tăng lên 25 khối.

![Danh sách tồn kho](Screenshots/06-Kho.png)

Tích **Chỉ hiện hàng sắp hết** để lọc hàng có tồn kho thấp. Trong dữ liệu thử nghiệm, Sơn Jotun còn 8 hộp, thấp hơn mức cảnh báo 10 hộp.

![Lọc hàng sắp hết](Screenshots/06-HangSapHet.png)

### 4.7. Chấm công (UC10)

Quản trị viên chọn nhân viên rồi nhấn **Chấm công** để ghi nhận thời gian hiện tại. Nhân viên chỉ có thể chấm công cho chính mình. Màn hình hỗ trợ xuất Excel.

![Giao diện chấm công](Screenshots/07-ChamCong.png)

Ví dụ: chấm công cho hai nhân viên, chương trình hiển thị tên và thời gian đã ghi nhận trong bảng.

![Kết quả chấm công](Screenshots/07-ChamCong-1.png)

### 4.8. Quản lý danh mục

Các màn hình danh mục có các nút **Thêm**, **Sửa**, **Xóa**, **Mới** và **Xuất Excel**. Người dùng chọn một dòng để chỉnh sửa hoặc xóa, hoặc nhấn **Mới** để nhập thông tin mới.

#### Khách hàng (UC03)

Quản lý mã khách hàng, tên, số điện thoại và địa chỉ.

![Quản lý khách hàng](Screenshots/08-KhachHang.png)

#### Nhà cung cấp (UC04)

Quản lý mã nhà cung cấp, tên, số điện thoại và địa chỉ.

![Quản lý nhà cung cấp](Screenshots/09-NhaCungCap.png)

#### Loại hàng (UC05)

Quản lý mã loại và tên loại vật liệu xây dựng.

![Quản lý loại hàng](Screenshots/10-LoaiHang.png)

#### Hàng hóa (UC06)

Quản lý mã hàng, tên hàng, mã loại, đơn vị tính, giá bán và mức cảnh báo tồn kho.

![Quản lý hàng hóa](Screenshots/11-HangHoa.png)

#### Nhân viên (UC12)

Quản trị viên quản lý thông tin mã nhân viên, tên, mã chức vụ, số điện thoại và địa chỉ.

![Quản lý nhân viên](Screenshots/12-NhanVien.png)

### 4.9. Quản lý tài khoản (UC13)

Quản trị viên có thể tạo tài khoản cho nhân viên, cấp quyền quản trị, khóa hoặc mở khóa tài khoản và đặt lại mật khẩu.

![Quản lý tài khoản](Screenshots/13-TaiKhoan.png)

Chọn tài khoản `NV02` và nhấn **Khóa tài khoản**. Trạng thái chuyển sang **Bị khóa**, sau đó quản trị viên có thể mở khóa lại. Theo đặc tả UC01, chương trình cũng tự khóa tài khoản sau 5 lần nhập sai mật khẩu liên tiếp.

![Khóa tài khoản](Screenshots/13-KhoaTaiKhoan.png)

### 4.10. Đổi mật khẩu (UC02)

Chọn **Tài khoản > Đổi mật khẩu**, nhập mật khẩu hiện tại, mật khẩu mới và nhập lại mật khẩu mới. Mật khẩu mới yêu cầu tối thiểu 6 ký tự.

![Đổi mật khẩu](Screenshots/14-DoiMatKhau.png)

### 4.11. Trợ giúp

Chọn **Trợ giúp** để xem hướng dẫn sử dụng các chức năng chính của phần mềm.

![Hướng dẫn sử dụng](Screenshots/15-HuongDan.png)

### 4.12. Giao diện nhân viên và phân quyền

Đăng nhập bằng tài khoản nhân viên `NV02`. So với quản trị viên, giao diện nhân viên không hiển thị chức năng hóa đơn và công nợ, quản lý nhân viên và quản lý tài khoản.

![Màn hình nhân viên](Screenshots/16-MainEmployee.png)

### 4.13. Đăng xuất

Chọn **Tài khoản > Đăng xuất**. Chương trình trở lại màn hình đăng nhập để người dùng có thể sử dụng tài khoản khác.

![Đăng xuất](Screenshots/17-DangXuat.png)

## 5. Kết quả chạy thử

Các số liệu dưới đây lấy từ phiên chạy minh họa trong thư mục `Screenshots`, không phải toàn bộ bộ kiểm thử của báo cáo.

| Nội dung kiểm tra | Kết quả quan sát được |
| --- | --- |
| Đăng nhập theo hai quyền | Hiển thị giao diện quản trị và nhân viên khác nhau. |
| Bán 5 khối Cát loại 1 | Lập hóa đơn 1.500.000 đồng, khách trả 1.000.000 đồng. |
| Nhập thêm 10 khối Cát loại 1 | Lưu phiếu nhập 2.500.000 đồng; tồn kho sau hai giao dịch là 25 khối. |
| Thu thêm 200.000 đồng | Đã trả 1.200.000 đồng, còn nợ 300.000 đồng. |
| Lọc hàng sắp hết | Sơn Jotun còn 8 hộp, dưới mức cảnh báo 10 hộp. |
| Chấm công | Ghi nhận thời gian cho hai nhân viên. |
| Khóa tài khoản | NV02 chuyển sang trạng thái bị khóa, sau đó được mở khóa để đăng nhập lại. |
| Xuất Excel | Xuất được danh sách hóa đơn và mở tệp kết quả. |
| Đăng xuất | Quay về màn hình đăng nhập. |

## 6. Kết luận và hướng phát triển

Đồ án xây dựng được ứng dụng quản lý vật tư xây dựng với 13 Use Case, hai nhóm quyền và các nghiệp vụ chính liên kết với cơ sở dữ liệu PostgreSQL. Các màn hình minh họa cho thấy luồng bán hàng, nhập kho và thu nợ hoạt động trên dữ liệu thử nghiệm.

Một số nội dung còn có thể hoàn thiện theo báo cáo đồ án:

- Thay ô nhập mã loại hàng và mã chức vụ bằng hộp chọn để giảm sai sót nhập liệu.
- Bổ sung tra cứu lịch sử phiếu nhập, công nợ nhà cung cấp và thống kê doanh thu.
- Hỗ trợ in hóa đơn, phiếu nhập và các báo cáo trực quan.
- Tách chuỗi kết nối khỏi mã nguồn; cải thiện bảo mật mật khẩu cho môi trường triển khai thực tế.

Nhóm 18 xin cảm ơn ThS. Cấn Đức Điệp đã hướng dẫn thực hiện đồ án và mong nhận được góp ý để hoàn thiện sản phẩm.
