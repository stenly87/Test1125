using System;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace TestApplication.DB;

public class ResultRepository
{
    MySqlConnection connection;
    public ResultRepository(IOptions<DatabaseConnection> option)
    {
        connection = new MySqlConnection(option.
            Value.ConnectionString);
    }

    public void InsertResult(Result result)
    {
        string sql = "insert into Results values (0, @user, @testid, @score, @grade, @date)";
        try
        {
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            {
                mc.Parameters.AddWithValue("user", result.Username);
                mc.Parameters.AddWithValue("score", result.Score);
                mc.Parameters.AddWithValue("grade", result.Grade);
                mc.Parameters.AddWithValue("date", result.Date);
                mc.Parameters.AddWithValue("testid", result.TestId);
                mc.ExecuteNonQuery();
            }
            connection.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}