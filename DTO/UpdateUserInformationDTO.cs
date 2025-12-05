using Microsoft.AspNetCore.Http;

namespace WebApplication1.DTO
{
    public class UpdateUserInformationDTO
    {
        public string Email { get; set; } = string.Empty;   // xác định user

        public string Name { get; set; } = string.Empty;

        public int RegionId { get; set; }

        // file upload avatar
        public IFormFile Avatar { get; set; } = default!;
    }
}
