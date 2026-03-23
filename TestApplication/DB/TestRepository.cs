using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace TestApplication.DB;

public class TestRepository
{
    MySqlConnection connection;
    public TestRepository(IOptions<DatabaseConnection> conString)
    {
        connection = new MySqlConnection(conString.Value.ConnectionString);
    }

    public List<TestData> GetAll()
    {
        List<TestData> data = new List<TestData>();
        try
        {
            connection.Open();
            string sql = "select * from Tests;";
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    data.Add(new TestData
                    {
                        Id =  dr.GetInt32("id"),
                        Title = dr.GetString("title")
                    });
                }
            }
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }
        return data;
    }
}