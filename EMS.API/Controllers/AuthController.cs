using EMS.API.Helpers;
using EMS.Application.DTOs.Auth;
using EMS.Contracts.Auth;
using EMS.Contracts.Common;
using EMS.Domain.Entities;
using EMS.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenGenerator _tokenGenerator;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _tokenGenerator = new JwtTokenGenerator(config);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register(RegisterRequestDto dto)
        {
            if (_context.Users.Any(x => x.Email == dto.Email))
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "User already exists",
                    Data = null
                });

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                Role = dto.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var employee = new Employee
            {
                UserId = user.Id,
                Name = dto.Name ?? user.Name ?? user.Email.Split('@')[0],
                Department = "N/A",
                Designation = "N/A",
                DateOfJoining = DateTime.Now,
                IsActive = true
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "User registered successfully",
                Data = null
            });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login(LoginRequestDto dto)
        {
            var hashedPassword = PasswordHelper.HashPassword(dto.Password);

            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email && x.PasswordHash == hashedPassword);

            if (user == null)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Invalid credentials",
                    Data = null
                });
            }

            var token = _tokenGenerator.GenerateToken(user);

            return Ok(new ApiResponse<AuthResponseDto>
            {
                Success = true,
                Message = "Login successful",
                Data = new AuthResponseDto
                {
                    Token = token,
                    Role = user.Role
                }
            });
        }
    }
}
