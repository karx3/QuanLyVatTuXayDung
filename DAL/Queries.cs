using System.Data;
using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.DAL;

public static class Queries
{
    // PostgreSQL không chấp nhận DateTime kind Local cho cột timestamp
    private static DateTime Naive(DateTime d) => DateTime.SpecifyKind(d.Date, DateTimeKind.Unspecified);

    public static DataTable KhachHang() =>
        Db.Query(@"SELECT makh AS ""MaKH"", tenkh AS ""TenKH"" FROM khachhang ORDER BY tenkh");

    public static DataTable HangHoa() =>
        Db.Query(@"SELECT h.mahh AS ""MaHH"", h.tenhh AS ""TenHH"", h.donvitinh AS ""DonViTinh"",
                          h.giaban AS ""GiaBan"", h.soluongton AS ""SoLuongTon"", h.muccanhbao AS ""MucCanhBao"",
                          l.tenloai AS ""TenLoai""
                   FROM hanghoa h JOIN loaihang l ON l.maloai = h.maloai
                   ORDER BY h.tenhh");

    public static DataTable TonKho(bool chiSapHet) =>
        Db.Query(@"SELECT h.mahh AS ""MaHH"", h.tenhh AS ""TenHH"", l.tenloai AS ""TenLoai"",
                          h.donvitinh AS ""DonViTinh"", h.giaban AS ""GiaBan"",
                          h.soluongton AS ""SoLuongTon"", h.muccanhbao AS ""MucCanhBao""
                   FROM hanghoa h JOIN loaihang l ON l.maloai = h.maloai
                   WHERE @chi = 0 OR h.soluongton <= h.muccanhbao
                   ORDER BY h.soluongton",
            new NpgsqlParameter("@chi", chiSapHet ? 1 : 0));

    // trangThai = "" nghĩa là tất cả
    public static DataTable HoaDon(DateTime tu, DateTime den, string trangThai) =>
        Db.Query(@"SELECT hd.mahd AS ""MaHD"", hd.ngaylap AS ""NgayLap"", kh.tenkh AS ""TenKH"",
                          nv.tennv AS ""TenNV"", hd.tongtien AS ""TongTien"", hd.datra AS ""DaTra"",
                          hd.conlai AS ""ConLai"", hd.trangthai AS ""TrangThai""
                   FROM hoadon hd
                   JOIN khachhang kh ON kh.makh = hd.makh
                   JOIN nhanvien nv ON nv.manv = hd.manv
                   WHERE hd.ngaylap >= @tu AND hd.ngaylap < @den
                     AND (@tt = '' OR hd.trangthai = @tt)
                   ORDER BY hd.ngaylap DESC",
            new NpgsqlParameter("@tu", Naive(tu)),
            new NpgsqlParameter("@den", Naive(den).AddDays(1)),
            new NpgsqlParameter("@tt", trangThai));

    public static DataTable ChiTietHoaDon(int maHD) =>
        Db.Query(@"SELECT ct.mahh AS ""MaHH"", h.tenhh AS ""TenHH"", ct.soluong AS ""SoLuong"",
                          ct.dongia AS ""DonGia"", ct.thanhtien AS ""ThanhTien""
                   FROM chitiethoadon ct JOIN hanghoa h ON h.mahh = ct.mahh
                   WHERE ct.mahd = @hd",
            new NpgsqlParameter("@hd", maHD));

    public static DataTable CongNo() =>
        Db.Query(@"SELECT kh.makh AS ""MaKH"", kh.tenkh AS ""TenKH"", SUM(hd.conlai) AS ""CongNo""
                   FROM hoadon hd JOIN khachhang kh ON kh.makh = hd.makh
                   GROUP BY kh.makh, kh.tenkh
                   HAVING SUM(hd.conlai) > 0
                   ORDER BY ""CongNo"" DESC");

    public static DataTable NhaCungCap() =>
        Db.Query(@"SELECT mancc AS ""MaNCC"", tenncc AS ""TenNCC"" FROM nhacungcap ORDER BY tenncc");

    public static DataTable NhanVien() =>
        Db.Query(@"SELECT manv AS ""MaNV"", tennv AS ""TenNV"" FROM nhanvien WHERE trangthai ORDER BY tennv");

    public static DataTable ChamCong() =>
        Db.Query(@"SELECT c.id AS ""STT"", n.tennv AS ""Nhân viên"", c.ngaycham AS ""Thời gian"",
                          COALESCE(c.ghichu, '') AS ""Ghi chú""
                   FROM chamcong c JOIN nhanvien n ON n.manv = c.manv
                   ORDER BY c.ngaycham DESC LIMIT 200");

    public static DataTable NhanVienChuaCoTaiKhoan() =>
        Db.Query(@"SELECT manv AS ""MaNV"", tennv AS ""TenNV"" FROM nhanvien
                   WHERE manv NOT IN (SELECT manv FROM taikhoan WHERE manv IS NOT NULL)
                   ORDER BY tennv");

    public static DataTable TaiKhoan() =>
        Db.Query(@"SELECT t.tendangnhap AS ""Tài khoản"", COALESCE(n.tennv, '') AS ""Nhân viên"",
                          t.loaitk AS ""Loại"", t.solansai AS ""Số lần sai"",
                          CASE WHEN t.trangthai THEN 'Hoạt động' ELSE 'Bị khóa' END AS ""Trạng thái""
                   FROM taikhoan t LEFT JOIN nhanvien n ON n.manv = t.manv
                   ORDER BY t.tendangnhap");
}
