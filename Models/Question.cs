namespace WebApplication1.Models
{
    public class Question
    {
        public int QuestionId { get; set; }

        public string ContentQuestion { get; set; } = string.Empty;

        public int Answer { get; set; }


        public string Option1 { get; set; } = string.Empty;
        public string Option2 { get; set; } = string.Empty;
        public string Option3 { get; set; } = string.Empty;
        public string Option4 { get; set; } = string.Empty;

        // FK tới GameLevel
        public int LevelId { get; set; }
        public GameLevel? GameLevel { get; set; }
    }
}
