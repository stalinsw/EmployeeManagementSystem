using EMS.Domain.Enums;

namespace EMS.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public UserRole Role { get; set; }
    }
}
