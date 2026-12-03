using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.BLL;

public static class NhanSuBLL
{
    public static void ChamCong(string maNV) =>
        Db.Execute("INSERT INTO chamcong (manv) VALUES (@nv)", new NpgsqlParameter("@nv", maNV));
}
