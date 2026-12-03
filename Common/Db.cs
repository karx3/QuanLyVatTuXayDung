using System.Data;
using Npgsql;

namespace QLVLXD.Common;

public static class Db
{
    // Sửa Host, Port, Password cho đúng PostgreSQL trên máy bạn
    public const string ConnectionString =
        "Host=localhost;Port=5432;Database=qlvlxd;Username=postgres;Password=YOUR_PASSWORD";

    public static DataTable Query(string sql, params NpgsqlParameter[] ps)
    {
        using var con = new NpgsqlConnection(ConnectionString);
        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddRange(ps);
        using var da = new NpgsqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static int Execute(string sql, params NpgsqlParameter[] ps)
    {
        using var con = new NpgsqlConnection(ConnectionString);
        con.Open();
        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteNonQuery();
    }

    public static object Scalar(string sql, params NpgsqlParameter[] ps)
    {
        using var con = new NpgsqlConnection(ConnectionString);
        con.Open();
        using var cmd = new NpgsqlCommand(sql, con);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteScalar();
    }

    // Nhiều lệnh trong một giao dịch: lỗi ở bước nào thì hủy toàn bộ
    public static void InTransaction(Action<NpgsqlConnection, NpgsqlTransaction> work)
    {
        using var con = new NpgsqlConnection(ConnectionString);
        con.Open();
        using var tran = con.BeginTransaction();
        try
        {
            work(con, tran);
            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public static int ExecTx(NpgsqlConnection con, NpgsqlTransaction tran, string sql, params NpgsqlParameter[] ps)
    {
        using var cmd = new NpgsqlCommand(sql, con, tran);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteNonQuery();
    }

    public static object ScalarTx(NpgsqlConnection con, NpgsqlTransaction tran, string sql, params NpgsqlParameter[] ps)
    {
        using var cmd = new NpgsqlCommand(sql, con, tran);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteScalar();
    }
}
