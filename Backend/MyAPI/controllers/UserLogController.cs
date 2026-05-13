using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MyAPI.Models;

namespace MyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Login(UserLogin login)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (login.Username == "admin" && login.Password == "password")
            {
                var jwt = HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("Jwt");
                var issuer = jwt["Issuer"] ?? "MyAPI";
                var audience = jwt["Audience"] ?? "MyAPIClient";
                var key = jwt["Key"] ?? string.Empty;

                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
                var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, login.Username),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, login.Username)
                };

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: credentials);

                var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
                return Ok(new AuthTokenResponse(accessToken));
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }
    }
}