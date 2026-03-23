using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace TestApplication.DB;

public class QuestionRepository
{
    MySqlConnection connection;
    public QuestionRepository(IOptions<DatabaseConnection> connect)
    {
        connection = new MySqlConnection(connect.Value.ConnectionString);
    }

    public List<Question> GetQuestionsByTest(TestData test)
    {
        List<Question> result = new List<Question>();
        string sql = "select * from Questions where test_id = " + test.Id;
        try
        {
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    result.Add(new Question
                    {
                        Id = dr.GetInt32("id"),
                        Test_Id = dr.GetInt32("test_id"),
                        Question_Text = dr.GetString("question_text"),
                        Option_a = dr.GetString("option_a"),
                        Option_b = dr.GetString("option_b"),
                        Option_c = dr.GetString("option_c"),
                        CorrectOption = dr.GetChar("correct_option"),
                    });
                }
            }

            connection.Close();
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return result;
    }
}