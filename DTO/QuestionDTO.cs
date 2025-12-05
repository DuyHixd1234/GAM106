public class QuestionDTO
{
    public int QuestionId { get; set; }
    public string Content { get; set; } = "";
    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";
    public int CorrectAnswer { get; set; }
    public int LevelId { get; set; }
}
