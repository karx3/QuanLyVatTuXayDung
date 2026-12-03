using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.BLL;

public static class TaiKhoanBLL
{
    public const string MatKhauMacDinh = "123456";

    // Tên đăng nhập được lấy theo mã nhân viên
    public static void Tao(string maNV, bool quanTri) =>
        Db.Execute("INSERT INTO taikhoan (tendangnhap, matkhau, loaitk, manv) VALUES (@u, @p, @l, @u)",
            new NpgsqlParameter("@u", maNV),
            new NpgsqlParameter("@p", Security.Hash(MatKhauMacDinh)),
            new NpgsqlParameter("@l", quanTri ? "AD" : "NV"));

    public static void DatLai(string user) =>
        Db.Execute("UPDATE taikhoan SET matkhau = @p, solansai = 0 WHERE tendangnhap = @u",
            new NpgsqlParameter("@p", Security.Hash(MatKhauMacDinh)), new NpgsqlParameter("@u", user));

    public static void KhoaMo(string user, bool mo) =>
        Db.Execute("UPDATE taikhoan SET trangthai = @t, solansai = 0 WHERE tendangnhap = @u",
            new NpgsqlParameter("@t", mo), new NpgsqlParameter("@u", user));
}
