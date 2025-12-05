using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class GameLevel
    {
        [Key]
        public int LevelId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<Question>? Questions { get; set; }

        public ICollection<LevelResult>? LevelResults { get; set; }
    }
}
