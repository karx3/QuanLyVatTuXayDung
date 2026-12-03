using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.BLL;

public static class StockBLL
{
    public record Item(string MaHH, int SoLuong, decimal DonGia);

    // Lưu phiếu nhập: ghi phiếu và chi tiết, cộng tồn kho, ghi lịch sử kho trong một giao dịch
    public static int NhapHang(string maNCC, string maNV, IList<Item> items)
    {
        if (items.Count == 0) throw new InvalidOperationException("Phiếu nhập chưa có hàng.");
        decimal tongTien = items.Sum(i => i.SoLuong * i.DonGia);

        int maPN = 0;
        Db.InTransaction((con, tran) =>
        {
            maPN = Convert.ToInt32(Db.ScalarTx(con, tran,
                "INSERT INTO phieunhap (mancc, manv, tongtien) VALUES (@ncc, @nv, @tt) RETURNING mapn",
                new NpgsqlParameter("@ncc", maNCC), new NpgsqlParameter("@nv", maNV),
                new NpgsqlParameter("@tt", tongTien)));

            foreach (var it in items)
            {
                Db.ExecTx(con, tran,
                    "INSERT INTO chitietnhap (mapn, mahh, soluong, dongia) VALUES (@pn, @mh, @sl, @dg)",
                    new NpgsqlParameter("@pn", maPN), new NpgsqlParameter("@mh", it.MaHH),
                    new NpgsqlParameter("@sl", it.SoLuong), new NpgsqlParameter("@dg", it.DonGia));
                Db.ExecTx(con, tran, "UPDATE hanghoa SET soluongton = soluongton + @sl WHERE mahh = @mh",
                    new NpgsqlParameter("@sl", it.SoLuong), new NpgsqlParameter("@mh", it.MaHH));
                Db.ExecTx(con, tran,
                    "INSERT INTO lichsukho (mahh, loaigd, soluong, mathamchieu) VALUES (@mh, 'NHAP', @sl, @pn)",
                    new NpgsqlParameter("@mh", it.MaHH), new NpgsqlParameter("@sl", it.SoLuong),
                    new NpgsqlParameter("@pn", maPN));
            }
        });
        return maPN;
    }
}
