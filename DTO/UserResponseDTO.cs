namespace WebApplication1.DTO
{
    public class UserResponseDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public int RegionId { get; set; }
        public string LinkAvatar { get; set; } = "";
    }
}
