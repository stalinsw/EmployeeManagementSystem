using EMS.Domain.Enums;

namespace EMS.Contracts.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public UserRole Role { get; set; }
    }
}
