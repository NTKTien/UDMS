using System.Data;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

//Ket noi database 
public static class OracleHelper
{
    public static string ConnectionString { get; set; }

    public static void SetConnection(string user, string password, string role)
    {
        string connRole = "";

        if (role != "default")
        {
            connRole = $"DBA Privilege={role};";
        }

        ConnectionString = $"User Id={user};Password={password};{connRole}Data Source=localhost:1521/xe;";
        GlobalInfo.ConnectionString = ConnectionString;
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
