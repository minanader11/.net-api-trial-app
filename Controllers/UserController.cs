using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiApp.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ApiApp.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController(JwtOptions jwtOptions,ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpPost]
        [Route("auth")]
        public ActionResult<string> authenticateUser(AuthentcationRequest request) {
            var user = dbContext.Set<User>().FirstOrDefault(user=> user.Name==request.userName&& user.password==request.password);
            if (user == null)
            {
                return Unauthorized();
            }
            else
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDEsriptor = new SecurityTokenDescriptor
                {
                    Issuer = jwtOptions.Issuer,
                    Audience = jwtOptions.Audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)), SecurityAlgorithms.HmacSha256),
                    Subject = new ClaimsIdentity(new Claim[] {
                    new(ClaimTypes.NameIdentifier,user.id.ToString()),
                    new(ClaimTypes.Name,user.Name.ToString()) 

                })
                };
                var securitytoken = tokenHandler.CreateToken(tokenDEsriptor);
                var accessToken = tokenHandler.WriteToken(securitytoken);
                return Ok(accessToken);
            }
        }
    }
}
