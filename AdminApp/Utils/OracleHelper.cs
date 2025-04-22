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

    public static void SetConnection(string user, string password, string pdbName)
    {
        ConnectionString = $"User Id={user};Password={password};Data Source=localhost:1521/{pdbName};";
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

    public static DataTable ExecuteQuery(string query)
    {
        using (var conn = new OracleConnection(ConnectionString))
        {
            var dt = new DataTable();
            var cmd = new OracleCommand(query, conn);
            conn.Open();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }
    }

    public static void ExecuteNonQuery(string sql)
    {
        using (var conn = new OracleConnection(ConnectionString))
        {
            var cmd = new OracleCommand(sql, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
