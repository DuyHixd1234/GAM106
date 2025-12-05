namespace WebApplication1.Models
{
    public class LevelResult
    {
        public int LevelResultId { get; set; }

        // Theo lỗi compiler
        public int UserId { get; set; }

        public int LevelId { get; set; }

        public int Score { get; set; }

        public DateTime CompletionDate { get; set; }

        public User? User { get; set; }

        public GameLevel? Level { get; set; }
    }
}
