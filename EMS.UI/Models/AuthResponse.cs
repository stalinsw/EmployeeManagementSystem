using EMS.Domain.Enums;

namespace EMS.UI.Models
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public UserRole Role { get; set; }
    }
}
