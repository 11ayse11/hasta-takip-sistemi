using HastaTakip.Backend.Data;
using HastaTakip.Backend.Data.Entities;
using HastaTakip.Backend.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HastaTakip.Backend.Controllers
{
    
        [ApiController]
        [Route("api/[controller]")]
        public class AuthController : ControllerBase
        {
            private readonly HastaTakipDbContext _context;
            private readonly IConfiguration _configuration;

            public AuthController(HastaTakipDbContext context, IConfiguration configuration)
            {
                _context = context;
                _configuration = configuration;
            }

            [HttpPost("login")]
            public IActionResult Login(LoginRequest request)
            {
                var user = _context.Users.FirstOrDefault(x => x.Username == request.Username);

                if (user == null)
                    return Unauthorized("Kullanici bulunamadi");

                if (!PasswordHelper.Verify(request.Password, user.PasswordHash))
                    return Unauthorized("Sifre hatali");

                var token = GenerateToken(user);

                return Ok(new { token });
            }

            private string GenerateToken(User user)
            {
                var claims = new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
                );

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(
                        int.Parse(_configuration["Jwt:ExpireMinutes"]!)
                    ),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
        }

        public class LoginRequest
        {
            public string Username { get; set; } = null!;
            public string Password { get; set; } = null!;
        
    }
}
