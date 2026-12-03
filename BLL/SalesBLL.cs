using Npgsql;
using QLVLXD.Common;

namespace QLVLXD.BLL;

public static class SalesBLL
{
    public record Item(string MaHH, int SoLuong, decimal DonGia);

    // Lập hóa đơn: khóa dòng hàng, kiểm tra tồn kho, trừ kho, ghi chi tiết và khoản trả đầu tiên (nếu có)
    public static int LapHoaDon(string maKH, string maNV, IList<Item> items, decimal daTra)
    {
        if (items.Count == 0) throw new InvalidOperationException("Hóa đơn chưa có hàng.");
        decimal tongTien = items.Sum(i => i.SoLuong * i.DonGia);
        if (daTra < 0 || daTra > tongTien) throw new InvalidOperationException("Số tiền trả không hợp lệ.");

        int maHD = 0;
        Db.InTransaction((con, tran) =>
        {
            foreach (var it in items)
            {
                int ton = Convert.ToInt32(Db.ScalarTx(con, tran,
                    "SELECT soluongton FROM hanghoa WHERE mahh = @mh FOR UPDATE",
                    new NpgsqlParameter("@mh", it.MaHH)));
                if (ton < it.SoLuong)
                    throw new InvalidOperationException($"Mặt hàng {it.MaHH} chỉ còn {ton} trong kho.");
            }

            maHD = Convert.ToInt32(Db.ScalarTx(con, tran,
                "INSERT INTO hoadon (makh, manv, tongtien, datra) VALUES (@kh, @nv, @tt, @dt) RETURNING mahd",
                new NpgsqlParameter("@kh", maKH), new NpgsqlParameter("@nv", maNV),
                new NpgsqlParameter("@tt", tongTien), new NpgsqlParameter("@dt", daTra)));

            foreach (var it in items)
            {
                Db.ExecTx(con, tran,
                    "INSERT INTO chitiethoadon (mahd, mahh, soluong, dongia) VALUES (@hd, @mh, @sl, @dg)",
                    new NpgsqlParameter("@hd", maHD), new NpgsqlParameter("@mh", it.MaHH),
                    new NpgsqlParameter("@sl", it.SoLuong), new NpgsqlParameter("@dg", it.DonGia));
                Db.ExecTx(con, tran, "UPDATE hanghoa SET soluongton = soluongton - @sl WHERE mahh = @mh",
                    new NpgsqlParameter("@sl", it.SoLuong), new NpgsqlParameter("@mh", it.MaHH));
                Db.ExecTx(con, tran,
                    "INSERT INTO lichsukho (mahh, loaigd, soluong, mathamchieu) VALUES (@mh, 'BAN', @sl, @hd)",
                    new NpgsqlParameter("@mh", it.MaHH), new NpgsqlParameter("@sl", it.SoLuong),
                    new NpgsqlParameter("@hd", maHD));
            }

            if (daTra > 0)
                Db.ExecTx(con, tran,
                    "INSERT INTO thanhtoan (mahd, sotien, ghichu) VALUES (@hd, @st, 'Trả khi lập hóa đơn')",
                    new NpgsqlParameter("@hd", maHD), new NpgsqlParameter("@st", daTra));

            CapNhatTrangThai(con, tran, maHD);
        });
        return maHD;
    }

    // Thu thêm tiền cho hóa đơn còn nợ (trả một phần hoặc trả hết)
    public static void ThanhToan(int maHD, decimal soTien)
    {
        if (soTien <= 0) throw new InvalidOperationException("Số tiền phải lớn hơn 0.");

        Db.InTransaction((con, tran) =>
        {
            int dong = Db.ExecTx(con, tran,
                "UPDATE hoadon SET datra = datra + @st WHERE mahd = @hd AND datra + @st <= tongtien",
                new NpgsqlParameter("@st", soTien), new NpgsqlParameter("@hd", maHD));
            if (dong == 0) throw new InvalidOperationException("Số tiền vượt quá số còn nợ của hóa đơn.");

            Db.ExecTx(con, tran, "INSERT INTO thanhtoan (mahd, sotien, ghichu) VALUES (@hd, @st, 'Thu nợ')",
                new NpgsqlParameter("@hd", maHD), new NpgsqlParameter("@st", soTien));
            CapNhatTrangThai(con, tran, maHD);
        });
    }

    private static void CapNhatTrangThai(NpgsqlConnection con, NpgsqlTransaction tran, int maHD)
    {
        Db.ExecTx(con, tran, @"UPDATE hoadon SET trangthai = CASE
                                  WHEN datra = 0 THEN 'Chưa thanh toán'
                                  WHEN datra < tongtien THEN 'Thanh toán một phần'
                                  ELSE 'Đã thanh toán' END
                               WHERE mahd = @hd",
            new NpgsqlParameter("@hd", maHD));
    }
}
