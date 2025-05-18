using System;
using System.Data;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

//Ket noi database 
public static class OracleHelper
{
    public static string ConnectionString { get; set; }

    private static OracleConnection connection;

    public static void SetConnection(string user, string password)
    {
        ConnectionString = $"User Id={user};Password={password};Data Source=localhost:1521/PDBQLDLNB;";
        connection = new OracleConnection(ConnectionString);
        connection.Open();

        GlobalInfo.ConnectionString = ConnectionString;
        GlobalInfo.CurrentUsername = user;
    }

    public static void CloseConnection()
    {
        if (connection != null && connection.State == ConnectionState.Open)
        {
            connection.Close();
        }
    }

    // Thực thi câu truy vấn trả về DataTable, dùng kết nối mở sẵn
    public static DataTable ExecuteQuery(string sql, params OracleParameter[] parameters)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new Exception("Connection is not opened.");

        using (var cmd = new OracleCommand(sql, connection))
        {
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            using (var da = new OracleDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

    // Thực thi câu lệnh không trả về (INSERT/UPDATE/DELETE)
    public static void ExecuteNonQuery(string sql, params OracleParameter[] parameters)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new Exception("Connection is not opened.");

        using (var cmd = new OracleCommand(sql, connection))
        {
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            cmd.ExecuteNonQuery();
        }
    }

}
