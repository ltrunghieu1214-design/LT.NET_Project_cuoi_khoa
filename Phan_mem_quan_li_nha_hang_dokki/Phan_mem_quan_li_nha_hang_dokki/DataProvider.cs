using System.Data;
using Microsoft.Data.SqlClient;
using Phan_mem_quan_li_nha_hang_dokki;

namespace order;

internal static class DataProvider
{
    public static DataTable ExecuteQuery(string sql, SqlParameter[]? parameters = null)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = new SqlCommand(sql, connection);
        if (parameters is not null)
            command.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static DataSet ExecuteDataSet(string sql, SqlParameter[]? parameters = null)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = new SqlCommand(sql, connection);
        if (parameters is not null)
            command.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(command);
        var dataSet = new DataSet();
        adapter.Fill(dataSet);
        return dataSet;
    }

    public static int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = new SqlCommand(sql, connection);
        if (parameters is not null)
            command.Parameters.AddRange(parameters);
        connection.Open();
        return command.ExecuteNonQuery();
    }
}
