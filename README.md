# Phần 1: Giới thiệu đề tài và thành viên

## Thành viên nhóm 18 – D19CNPM5

1. Đỗ Xuân Nhất – MSV: 24810310475 (Nhóm trưởng)
2. Vũ Đức Thanh – MSV: 24810310487
3. Nguyễn Nhật Hoàng – MSV: 24810310478

## Đề tài: Xây dựng hệ thống quản lý vật tư xây dựng

Phần mềm hỗ trợ quản lý việc nhập hàng, bán hàng, hóa đơn, công nợ, tồn kho và nhân viên tại cửa hàng vật liệu xây dựng.

Chương trình được viết bằng C# (.NET 8.0, Windows Forms), sử dụng PostgreSQL để lưu trữ dữ liệu. Mã nguồn được chia thành các thư mục BLL, DAL, GUI, Common và Database. Thư mục Screenshots chứa các hình ảnh chạy thử chương trình.

# Phần 2: Hướng dẫn sử dụng và hình ảnh giao diện

Để chạy chương trình, tạo cơ sở dữ liệu `qlvlxd` trên PostgreSQL và chạy file `Database/QLVLXD.sql` trên database mới. Chỉnh thông tin kết nối trong `Common/Db.cs` cho phù hợp với máy, sau đó mở `QLVLXD.slnx` bằng Visual Studio và nhấn F5.

## Màn hình đăng nhập

Nhập tài khoản và mật khẩu để đăng nhập vào hệ thống. Có thể dùng tài khoản mẫu `admin` / `admin123` hoặc `NV02` / `123456` để chạy thử trên máy cục bộ.

![Đăng nhập](Screenshots/01-Login.png)

## Giao diện chính

Sau khi đăng nhập, các chức năng được hiển thị trên thanh menu theo quyền của người dùng.

Giao diện quản trị viên:

![Quản trị viên](Screenshots/02-MainAdmin.png)

Giao diện nhân viên:

![Nhân viên](Screenshots/16-MainEmployee.png)

## Bán hàng

Chọn khách hàng, hàng hóa và số lượng rồi thêm vào hóa đơn.

![Bán hàng](Screenshots/03-BanHang.png)

Nhập số tiền khách trả và chọn **Thanh toán và lập HĐ**.

![Thêm hàng vào hóa đơn](Screenshots/03-BanHang-1.png)

![Lập hóa đơn thành công](Screenshots/03-BanHang-2.png)

## Nhập hàng

Chọn nhà cung cấp, hàng hóa, số lượng và giá nhập. Thêm hàng vào phiếu nhập rồi lưu để cập nhật tồn kho.

![Nhập hàng](Screenshots/04-NhapHang.png)

![Thêm hàng vào phiếu nhập](Screenshots/04-NhapHang-1.png)

![Lưu phiếu nhập](Screenshots/04-NhapHang-2.png)

## Hóa đơn và công nợ

Quản trị viên có thể xem danh sách hóa đơn, chi tiết hàng hóa và lọc hóa đơn theo ngày hoặc trạng thái thanh toán.

![Hóa đơn](Screenshots/05-HoaDon.png)

Chuyển sang tab Công nợ để xem số tiền khách hàng còn nợ.

![Công nợ](Screenshots/05-CongNo.png)

Chọn hóa đơn và nhấn **Thu tiền** để ghi nhận khoản thanh toán tiếp theo.

![Nhập số tiền thu](Screenshots/05-ThuTien-1.png)

![Hóa đơn sau khi thu tiền](Screenshots/05-ThuTien-2.png)

Nhấn **Xuất** để lưu danh sách hóa đơn thành file Excel.

![Xuất Excel](Screenshots/05-XuatExcel.png)

## Quản lý kho

Xem số lượng vật tư còn trong kho và mức cảnh báo của từng mặt hàng.

![Kho](Screenshots/06-Kho.png)

Tích vào ô **Chỉ hiện hàng sắp hết** để lọc những mặt hàng cần nhập thêm.

![Hàng sắp hết](Screenshots/06-HangSapHet.png)

## Chấm công

Chọn nhân viên và nhấn Chấm công để ghi lại thời gian làm việc. Nhân viên chỉ chấm công cho chính mình.

![Chấm công](Screenshots/07-ChamCong.png)

![Danh sách chấm công](Screenshots/07-ChamCong-1.png)

## Quản lý khách hàng

Xem, thêm, sửa, xóa thông tin khách hàng và xuất danh sách ra Excel.

![Khách hàng](Screenshots/08-KhachHang.png)

## Quản lý nhà cung cấp

Quản lý thông tin các nhà cung cấp phục vụ việc nhập hàng.

![Nhà cung cấp](Screenshots/09-NhaCungCap.png)

## Quản lý loại hàng

Thêm, sửa hoặc xóa các nhóm vật liệu xây dựng.

![Loại hàng](Screenshots/10-LoaiHang.png)

## Quản lý hàng hóa

Quản lý mã hàng, tên hàng, loại hàng, đơn vị tính, giá bán và mức cảnh báo tồn kho.

![Hàng hóa](Screenshots/11-HangHoa.png)

## Quản lý nhân viên

Quản trị viên có thể xem và cập nhật thông tin nhân viên trong cửa hàng.

![Nhân viên](Screenshots/12-NhanVien.png)

## Quản lý tài khoản

Quản trị viên có thể tạo tài khoản, đặt lại mật khẩu và khóa hoặc mở khóa tài khoản nhân viên.

![Quản lý tài khoản](Screenshots/13-TaiKhoan.png)

![Khóa tài khoản](Screenshots/13-KhoaTaiKhoan.png)

## Đổi mật khẩu

Nhập mật khẩu hiện tại, mật khẩu mới và xác nhận mật khẩu để thay đổi.

![Đổi mật khẩu](Screenshots/14-DoiMatKhau.png)

## Hướng dẫn sử dụng

Có thể xem hướng dẫn các chức năng trong menu Trợ giúp.

![Hướng dẫn sử dụng](Screenshots/15-HuongDan.png)

## Đăng xuất

Chọn Tài khoản > Đăng xuất để trở về màn hình đăng nhập.

![Đăng xuất](Screenshots/17-DangXuat.png)

# Phần 3: Kết luận

Nhóm đã xây dựng phần mềm quản lý vật tư xây dựng với các chức năng chính phục vụ hoạt động của cửa hàng. Nội dung phân tích và thiết kế hệ thống được trình bày chi tiết trong báo cáo đồ án.

Nhóm chúng em xin cảm ơn thầy đã hướng dẫn và mong nhận được góp ý để hoàn thiện bài làm.
