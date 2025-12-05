using System.Text.Json.Serialization;

namespace WebApplication1.Models
{
    public class Role
    {
        public int roleId { get; set; }
        public string Name { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<User>? Users { get; set; }
    }
}
