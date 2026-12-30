using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CIB.Data;
using CIB.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly dbcontext dbcontext;
        private readonly tokenModel1 tokenModel;

        public LoginController(dbcontext dbcontext, IOptions<tokenModel1> tokenOptions)
        {
            this.dbcontext = dbcontext;
            this.tokenModel = tokenOptions.Value;
        }

        [HttpPost]
        public async Task<IActionResult> login([FromBody] logindto logindto)
        {
            var user = await dbcontext.Set<users>().FirstOrDefaultAsync(u => u.Email == logindto.Email);
            if (user == null)
                return Unauthorized("Invalid email or password");

            bool isvalid = BCrypt.Net.BCrypt.Verify(logindto.password, user.password);
            if (!isvalid)
                return Unauthorized("Invalid email or password");



            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenModel.signkey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role ?? "User") // default role لو مش موجود
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = credentials,
                Issuer = tokenModel.Issuer,
                Audience = tokenModel.Aidience
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);



            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Description,
                Token = accessToken
            });
        }
    }
}
