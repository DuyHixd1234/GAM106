using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.DTO;
using WebApplication1.Services; // IEmailService, EmailRequest
using System.IO;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class APIGameController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ResponseApi _response;
        private readonly IEmailService _emailService;

        public APIGameController(ApplicationDbContext db, IEmailService emailService)
{
    _db = db;
    _emailService = emailService;
    _response = new ResponseApi();
    _backup = new BackupService(db);
}
        private readonly BackupService _backup;

        // ------------------ LAB 1: TEST ------------------

        [HttpGet("Hello")]
        public IActionResult Hello()
        {
            return Ok("Hello world!");
        }

[HttpPost("SendEmail")]
public async Task<IActionResult> SendEmail([FromBody] SendEmailDTO dto)
{
    try
    {
        await _emailService.SendEmailAsync(dto.ToEmail, dto.Subject, dto.Message);

        _response.IsSuccess = true;
        _response.Notification = "Gửi email thành công";
        _response.Data = null;

        return Ok(_response);
    }
    catch (Exception ex)
    {
        _response.IsSuccess = false;
        _response.Notification = "Lỗi gửi mail";
        _response.Data = ex.Message;

        return BadRequest(_response);
    }
}
        // ------------------ LAB 3: BÀI 2 ------------------

        // GET: /api/APIGame/GetAllGameLevel
        [HttpGet("GetAllGameLevel")]
        public async Task<IActionResult> GetAllGameLevel()
        {
            try
            {
                var levels = await _db.GameLevels.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu level thành công";
                var levelDtos = levels.Select(l => new GameLevelDTO
{
    LevelId = l.LevelId,
    Name = l.Title
}).ToList();

_response.Data = levelDtos;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // GET: /api/APIGame/GetAllQuestionGame
        [HttpGet("GetAllQuestionGame")]
        public async Task<IActionResult> GetAllQuestionGame()
        {
            try
            {
                var questions = await _db.Questions.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu câu hỏi thành công";
              var questionDtos = questions.Select(q => new QuestionDTO
{
    QuestionId = q.QuestionId,
    Content = q.ContentQuestion,
    OptionA = q.Option1,
    OptionB = q.Option2,
    OptionC = q.Option3,
    OptionD = q.Option4,
    CorrectAnswer = q.Answer,
    LevelId = q.LevelId
}).ToList();


_response.Data = questionDtos;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // GET: /api/APIGame/GetAllRegion
        [HttpGet("GetAllRegion")]
        public async Task<IActionResult> GetAllRegion()
        {
            try
            {
                var regions = await _db.Regions.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu vùng thành công";
                var regionDtos = regions.Select(r => new RegionDTO
{
    RegionId = r.regionId,
    Name = r.Name
}).ToList();

_response.Data = regionDtos;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // ------------------ LAB 3: BÀI 3 - REGISTER / LOGIN ------------------

        // POST: /api/APIGame/Register
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            try
            {
                // check trùng email
                var existed = await _db.Users
                    .FirstOrDefaultAsync(x => x.Email == registerDTO.Email);

                if (existed != null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Email đã được sử dụng";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                var user = new User
{
    username = registerDTO.Name,
    Email = registerDTO.Email,
    Password = registerDTO.Password,
    linkAvatar = registerDTO.LinkAvatar ?? "",
    regionId = registerDTO.RegionId,
    roleId = 2,
    otp = 0
};


                _db.Users.Add(user);
                await _db.SaveChangesAsync();
                _backup.BackupUsers();
                _response.IsSuccess = true;
                _response.Notification = "Đăng ký thành công";
                var userDto = new UserResponseDTO
{
    UserId = user.userId,
    Username = user.username,
    Email = user.Email,
    RegionId = user.regionId,
    LinkAvatar = user.linkAvatar
};

_response.Data = userDto;

                
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // POST: /api/APIGame/Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var user = await _db.Users
                    .Include(u => u.Region)
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(x =>
                        x.Email == loginRequest.Email &&
                        x.Password == loginRequest.Password);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Đăng nhập thất bại";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.Notification = "Đăng nhập thành công";
               var userDto = new UserResponseDTO
{
    UserId = user.userId,
    Username = user.username,
    Email = user.Email,
    RegionId = user.regionId,
    LinkAvatar = user.linkAvatar
};

_response.Data = userDto;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // ------------------ LAB 3: BÀI 4 - GET BY LEVEL ------------------

        // GET: /api/APIGame/GetAllQuestionGameByLevel/{levelId}
        [HttpGet("GetAllQuestionGameByLevel/{levelId}")]
        public async Task<IActionResult> GetAllQuestionGameByLevel(int levelId)
        {
            try
            {
                var questionGame = await _db.Questions
                    .Where(x => x.LevelId == levelId)
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu thành công";
                _response.Data = questionGame;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // ------------------ LAB 3: BÀI 5 - SAVE RESULT ------------------

        // POST: /api/APIGame/SaveResult
        [HttpPost("SaveResult")]
        public async Task<IActionResult> SaveResult([FromBody] LevelResultDTO levelResult)
        {
            try
            {
                var levelResultSave = new LevelResult
{
    UserId = levelResult.UserId,
    LevelId = levelResult.LevelId,
    Score = levelResult.Score,
    CompletionDate = DateTime.Now
};

                await _db.LevelResults.AddAsync(levelResultSave);
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lưu kết quả thành công";
                var resultDto = new LevelResultResponseDTO
{
    UserId = levelResultSave.UserId,
    LevelId = levelResultSave.LevelId,
    Score = levelResultSave.Score,
    CompletionDate = levelResultSave.CompletionDate.ToString("yyyy-MM-dd HH:mm")
};

_response.Data = resultDto;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // ------------------ LAB 3: BÀI 6 - RATING ------------------

        // GET: /api/APIGame/Rating/{idRegion}
        [HttpGet("Rating/{idRegion}")]
        public async Task<IActionResult> Rating(int idRegion)
        {
            try
            {
                // nếu idRegion > 0 -> lọc theo vùng, ngược lại -> tất cả
                if (idRegion > 0)
                {
                    var nameRegion = await _db.Regions
                        .Where(x => x.regionId == idRegion)
                        .Select(x => x.Name)
                        .FirstOrDefaultAsync();

                    if (nameRegion == null)
                    {
                        _response.IsSuccess = false;
                        _response.Notification = "Không tìm thấy khu vực";
                        _response.Data = null;
                        return BadRequest(_response);
                    }

                    var userByRegion = await _db.Users
                        .Where(x => x.regionId == idRegion)
                        .ToListAsync();

                    var resultLevelByRegion = await _db.LevelResults
                        .Where(x => userByRegion.Select(u => u.userId).Contains(x.UserId))
                        .ToListAsync();

                    var ratingVM = new RatingVM
                    {
                        NameRegion = nameRegion,
                        UserResultSums = new List<UserResultSum>()
                    };

                    foreach (var item in userByRegion)
                    {
                        var sumScore = resultLevelByRegion
                            .Where(x => x.UserId == item.userId)
                            .Sum(x => x.Score);

                        var sumLevel = resultLevelByRegion
                            .Where(x => x.UserId == item.userId)
                            .Count();

                        var userResultSum = new UserResultSum
                        {
                            NameUser = item.username,
                            SumScore = sumScore,
                            SumLevel = sumLevel
                        };

                        ratingVM.UserResultSums.Add(userResultSum);
                    }

                    _response.IsSuccess = true;
                    _response.Notification = "Lấy dữ liệu thành công";
                    _response.Data = ratingVM;
                    return Ok(_response);
                }
                else
                {
                    var users = await _db.Users.ToListAsync();
                    var resultLevel = await _db.LevelResults.ToListAsync();

                    var ratingVM = new RatingVM
                    {
                        NameRegion = "Tất cả",
                        UserResultSums = new List<UserResultSum>()
                    };

                    foreach (var item in users)
                    {
                        var sumScore = resultLevel
                            .Where(x => x.UserId == item.userId)
                            .Sum(x => x.Score);

                        var sumLevel = resultLevel
                            .Where(x => x.UserId == item.userId)
                            .Count();

                        var userResultSum = new UserResultSum
                        {
                            NameUser = item.username,
                            SumScore = sumScore,
                            SumLevel = sumLevel
                        };

                        ratingVM.UserResultSums.Add(userResultSum);
                    }

                    _response.IsSuccess = true;
                    _response.Notification = "Lấy dữ liệu thành công";
                    _response.Data = ratingVM;
                    return Ok(_response);
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // ------------------ LAB 3: BÀI 7 - USER INFORMATION ------------------

        // GET: /api/APIGame/GetUserInformation/{userId}
        [HttpGet("GetUserInformation/{userId}")]
        public async Task<IActionResult> GetUserInformation(int userId)
        {
            try
            {
                var user = await _db.Users
                    .Include(u => u.Region)
                    .FirstOrDefaultAsync(x => x.userId == userId);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                var userInformationVM = new UserInformationVM
                {
                    Name = user.username,
                    Email = user.Email,
                    Avatar = user.linkAvatar,
                    Region = user.Region?.Name ?? ""
                };

                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu thành công";
                var infoDto = new UserInfoDTO
{
    Name = user.username,
    Email = user.Email,
    Avatar = user.linkAvatar,
    Region = user.Region?.Name ?? ""
};

_response.Data = infoDto;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // ============================================================
        // =====================   LAB 4   =============================
        // ============================================================

        // --------- BÀI 1: ChangeUserPassword (PUT) ---------

        // PUT: /api/APIGame/ChangeUserPassword
        [HttpPut("ChangeUserPassword")]
        public async Task<IActionResult> ChangeUserPassword([FromBody] ChangePasswordDTO dto)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(x => x.userId == dto.UserId);


                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy user";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                if (user.Password != dto.OldPassword)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Mật khẩu cũ không đúng";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                user.Password = dto.NewPassword;
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Đổi mật khẩu thành công";
                _response.Data = null;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // --------- BÀI 2: UpdateUserInformation (PUT + upload avatar) ---------

        // PUT: /api/APIGame/UpdateUserInformation
        // gửi kiểu form-data trong Postman
        [HttpPut("UpdateUserInformation")]
        public async Task<IActionResult> UpdateUserInformation([FromForm] UpdateUserInformationDTO dto)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(x => x.Email == dto.Email);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy user";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                user.username = dto.Name;
                user.regionId = dto.RegionId;

                // xử lý upload avatar
                if (dto.Avatar != null && dto.Avatar.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "avatars");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Avatar.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.Avatar.CopyToAsync(stream);
                    }

                    // đường dẫn lưu vào DB (client dùng để load ảnh)
                    user.linkAvatar = "/avatars/" + fileName;
                }

                await _db.SaveChangesAsync();
                _backup.BackupUsers();
                _response.IsSuccess = true;
                _response.Notification = "Cập nhật thông tin thành công";
               var userDto = new UserResponseDTO
{
    UserId = user.userId,
    Username = user.username,
    Email = user.Email,
    RegionId = user.regionId,
    LinkAvatar = user.linkAvatar
};

_response.Data = userDto;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // --------- BÀI 3: DeleteAccount (DELETE) ---------

        // DELETE: /api/APIGame/DeleteAccount/{userId}
        [HttpDelete("DeleteAccount/{userId}")]
        public async Task<IActionResult> DeleteAccount(int userId)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(x => x.userId == userId);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy user";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                _db.Users.Remove(user);
                await _db.SaveChangesAsync();
                _backup.BackupUsers();
                _response.IsSuccess = true;
                _response.Notification = "Xóa tài khoản thành công";
                _response.Data = null;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // --------- BÀI 5: ForgotPassword / CheckOTP / ResetPassword ---------

        // POST: /api/APIGame/ForgotPassword
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(x => x.Email == dto.Email);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy user";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                // tạo OTP 6 số
                var rnd = new Random();
                var otp = rnd.Next(100000, 999999);

                user.otp = otp;
                await _db.SaveChangesAsync();

                // gửi mail
                var mail = new EmailRequest
                {
                    ToEmail = user.Email,
                    Subject = "OTP reset mật khẩu",
                    Body = $"Mã OTP để reset mật khẩu của bạn là: {otp}"
                };

                await _emailService.SendEmailAsync(
    user.Email,
    "Your OTP Code",
    "Your OTP is: " + user.otp
);


                _response.IsSuccess = true;
                _response.Notification = "Đã gửi OTP tới email";
                _response.Data = null;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // POST: /api/APIGame/CheckOTP
        [HttpPost("CheckOTP")]
        public async Task<IActionResult> CheckOTP([FromBody] CheckOTPDTO dto)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(x => x.Email == dto.Email);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy user";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                if (user.otp != dto.Otp)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "OTP không đúng";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.Notification = "OTP hợp lệ";
                _response.Data = null;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        // POST: /api/APIGame/ResetPassword
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(x => x.Email == dto.Email);

                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy user";
                    _response.Data = null;
                    return BadRequest(_response);
                }

                user.Password = dto.NewPassword;
                user.otp = 0; // clear OTP
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Đổi mật khẩu thành công";
                _response.Data = null;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }
        
    }
}
