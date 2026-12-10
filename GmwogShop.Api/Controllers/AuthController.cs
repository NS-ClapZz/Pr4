using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GmwogShop.Api.Data;
using GmwogShop.Api.Helpers;
using GmwogShop.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GmwogShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ShopDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(ShopDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Login) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Укажите логин и пароль.");

            var login = req.Login.Trim();
            if (login.Length < 3 || login.Length > 50)
                return BadRequest("Длина логина должна быть от 3 до 50 символов.");

            if (req.Password.Length < 4)
                return BadRequest("Пароль должен быть не короче 4 символов.");

            if (req.Password != req.ConfirmPassword)
                return BadRequest("Пароли не совпадают.");

            bool exists = await _db.Accounts.AnyAsync(a => a.Login == login);
            if (exists)
                return Conflict("Пользователь с таким логином уже существует.");

            var account = new Account
            {
                Login = login,
                PassHash = PasswordHelper.Hash(login, req.Password),
                RoleId = 1,
                RegDate = DateTime.Now
            };

            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();

            var roleTitle = "Customer";
            return Ok(new AuthResponse
            {
                Token = CreateToken(account, roleTitle),
                AccountId = account.AccountId,
                Login = account.Login,
                Role = roleTitle
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Login) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Укажите логин и пароль.");

            var login = req.Login.Trim();
            var account = await _db.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Login == login);

            if (account == null || !PasswordHelper.Verify(login, req.Password, account.PassHash))
                return Unauthorized("Неверный логин или пароль.");

            var roleTitle = account.Role.Title;
            return Ok(new AuthResponse
            {
                Token = CreateToken(account, roleTitle),
                AccountId = account.AccountId,
                Login = account.Login,
                Role = roleTitle
            });
        }

        private string CreateToken(Account account, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, account.AccountId.ToString()),
                new Claim(ClaimTypes.Name, account.Login),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
