using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using FutebolApi.Models;

namespace FutebolApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login(Login login)
        {
            if (login.Usuario == "admin" && login.Senha == "123")
            {
                var token = GerarToken(login.Usuario);
                return Ok(new { token });
            }

            return Unauthorized();
        }

        [Authorize]
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Acesso autorizado!");
        }

        private string GerarToken(string usuario)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key não configurada.");
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "FutebolApi";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "FutebolApi";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario)
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(100),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
