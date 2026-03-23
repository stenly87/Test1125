namespace TestApplication.DB;

public class Question
{
    public int Id { get; set; }
    public int Test_Id { get; set; }
    public string Question_Text { get; set; }
    public string Option_a { get; set; }
    public string Option_b { get; set; }
    public string Option_c { get; set; }
    public char CorrectOption { get; set; }
}