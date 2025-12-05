using System.Text.Json.Serialization;

namespace WebApplication1.Models
{
    public class User
    {
        public int userId { get; set; }

        public string username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        // Khóa ngoại tới Region
        public int regionId { get; set; }

        // Khóa ngoại tới Role
        public int roleId { get; set; }

        // OTP duy nhất
        public int otp { get; set; }

        public string linkAvatar { get; set; } = string.Empty;

        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public Region? Region { get; set; }

        public Role? Role { get; set; }

        [JsonIgnore]
        public ICollection<LevelResult>? LevelResults { get; set; }
    }
}
