public class RegisterDTO
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RegionId { get; set; }
    public int RoleId { get; set; }

    // Thêm 2 dòng này nếu API cần dùng
    public string Name { get; set; } = string.Empty;
    public string LinkAvatar { get; set; } = string.Empty;
}
