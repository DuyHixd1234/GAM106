using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.DTO;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AuthController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ===================== LOGIN =========================
        [HttpPost("Login")]
public async Task<IActionResult> Login([FromBody] LoginDTO model)
{
    if (!ModelState.IsValid)
        return BadRequest(new { isSuccess = false, message = "Thiếu thông tin" });

    // ✅ DÙNG USERNAME, KHÔNG PHẢI EMAIL NỮA
    var user = await _db.Users
        .Include(u => u.Region)
        .Include(u => u.Role)
        .FirstOrDefaultAsync(u => u.username == model.Username);

    if (user == null)
    {
        return Ok(new { isSuccess = false, message = "Tài khoản không tồn tại" });
    }

    if (user.Password != model.Password)
    {
        return Ok(new { isSuccess = false, message = "Sai mật khẩu" });
    }

    if (user.IsDeleted)
    {
        return Ok(new { isSuccess = false, message = "Tài khoản đã bị khóa" });
    }

    return Ok(new
    {
        isSuccess = true,
        message = "Đăng nhập thành công",
        data = new
        {
            user.userId,
            user.username,
            user.Email,
            region = user.Region?.Name,
            role = user.Role?.Name
        }
    });
}


        // ===================== REGISTER =========================
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { isSuccess = false, message = "Thiếu thông tin" });

            // Check username
            if (await _db.Users.AnyAsync(u => u.username == model.Username))
            {
                return Ok(new { isSuccess = false, message = "Username đã tồn tại" });
            }

            // Check email
            if (await _db.Users.AnyAsync(u => u.Email == model.Email))
            {
                return Ok(new { isSuccess = false, message = "Email đã tồn tại" });
            }

            var user = new User
            {
                username = model.Username,
                Password = model.Password,
                Email = model.Email,
                regionId = model.RegionId,
                roleId = 2, // mặc định User thường
                otp = 0,
                linkAvatar = "",
                IsDeleted = false
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "Đăng ký thành công" });
        }
    }
}
