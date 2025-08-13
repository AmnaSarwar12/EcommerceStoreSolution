using EcommerceStore.Api.DTO;
using EcommerceStore.Api.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EcommerceStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ECommerceDbContext _db;
        private readonly IConfiguration _configuration;

        public AuthController(ECommerceDbContext db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterDto dto)
        {
            if(await _db.Users.AnyAsync(u=>u.UserName == dto.UserName))
            {
                return BadRequest("User Already Exits");
            }
            using var hmac = new HMACSHA512();
            var user = new User
            {
                UserName = dto.UserName,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password)),
                passwordSalt = hmac.Key,
                Role = dto.Role
                
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok("User Registered Successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            if(user == null)
            {
                return Unauthorized("Invalid username or password");
            }
            using var hmac = new HMACSHA512(user.passwordSalt);
            var computeHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            if (!computeHash.SequenceEqual(user.PasswordHash))
            {
                return Unauthorized("Invalid username or password");
            }

            var token = GenerateJwtToken(user);
            return Ok(new
            {
                token,
                userId = user.Id,
                username = user.UserName,
                role = user.Role
            });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSetting = _configuration.GetSection("jwt");
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting["key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                issuer: jwtSetting["Issuer"],
                audience: jwtSetting["Audience"],
                claims:claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSetting["ExpiresInMinutes"])),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
