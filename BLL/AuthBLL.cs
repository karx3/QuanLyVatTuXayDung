using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.BLL;

public static class AuthBLL
{
    public const int SoLanSaiToiDa = 5;

    // Trả về null nếu đăng nhập thành công, ngược lại trả về thông báo lỗi
    public static string Login(string user, string pass)
    {
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
            return "Vui lòng nhập tài khoản và mật khẩu.";

        var dt = Db.Query(@"SELECT t.matkhau, t.loaitk, t.manv, t.trangthai, t.solansai,
                                   COALESCE(n.trangthai, TRUE) AS nvtrangthai
                            FROM taikhoan t
                            LEFT JOIN nhanvien n ON n.manv = t.manv
                            WHERE t.tendangnhap = @u",
            new NpgsqlParameter("@u", user));

        if (dt.Rows.Count == 0) return "Sai tài khoản hoặc mật khẩu.";
        var r = dt.Rows[0];

        if (!(bool)r["trangthai"]) return "Tài khoản đã bị khóa.";
        if (!(bool)r["nvtrangthai"]) return "Nhân viên này đã ngừng hoạt động.";

        if (Security.Hash(pass) != (string)r["matkhau"])
        {
            int soLanSai = (int)r["solansai"] + 1;
            Db.Execute(@"UPDATE taikhoan
                         SET solansai = @n,
                             trangthai = CASE WHEN @n >= @max THEN FALSE ELSE trangthai END
                         WHERE tendangnhap = @u",
                new NpgsqlParameter("@n", soLanSai),
                new NpgsqlParameter("@max", SoLanSaiToiDa),
                new NpgsqlParameter("@u", user));

            return soLanSai >= SoLanSaiToiDa
                ? "Nhập sai quá 5 lần, tài khoản đã bị khóa."
                : $"Sai mật khẩu. Còn {SoLanSaiToiDa - soLanSai} lần thử.";
        }

        Db.Execute("UPDATE taikhoan SET solansai = 0 WHERE tendangnhap = @u", new NpgsqlParameter("@u", user));
        Session.TenDangNhap = user;
        Session.MaNV = (string)r["manv"];
        Session.LoaiTK = (string)r["loaitk"];
        return null;
    }

    // Trả về null nếu đổi thành công
    public static string DoiMatKhau(string user, string matKhauCu, string matKhauMoi)
    {
        if (string.IsNullOrEmpty(matKhauMoi) || matKhauMoi.Length < 6)
            return "Mật khẩu mới tối thiểu 6 ký tự.";

        int dung = Convert.ToInt32(Db.Scalar(
            "SELECT COUNT(*) FROM taikhoan WHERE tendangnhap = @u AND matkhau = @p",
            new NpgsqlParameter("@u", user), new NpgsqlParameter("@p", Security.Hash(matKhauCu))));
        if (dung != 1) return "Mật khẩu hiện tại không đúng.";

        Db.Execute("UPDATE taikhoan SET matkhau = @p WHERE tendangnhap = @u",
            new NpgsqlParameter("@p", Security.Hash(matKhauMoi)), new NpgsqlParameter("@u", user));
        return null;
    }
}
