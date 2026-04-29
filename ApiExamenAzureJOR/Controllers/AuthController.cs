using ApiExamenAzureJOR.Helpers;
using ApiExamenAzureJOR.Models;
using ApiExamenAzureJOR.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace ApiExamenAzureJOR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UsuariosRepository repo;
        private readonly HelperActionOAuthService helper;

        public AuthController(UsuariosRepository repo, HelperActionOAuthService helper)
        {
            this.repo = repo;
            this.helper = helper;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<string>> Login([FromBody] LoginModel model)
        {
            Usuario usuario = await this.repo.GetUsuarioByEmailPasswordAsync(model.Email, model.Password);

            if (usuario == null)
            {
                return Unauthorized();
            }

            string token = this.CreateToken(usuario);
            return Ok(token);
        }

        private string CreateToken(Usuario user)
        {
            SigningCredentials credentials = new(this.helper.GetKeyToken(), SecurityAlgorithms.HmacSha256);

            string userJson = JsonSerializer.Serialize(user);
            string userDataCifrada = HelperCryptography.CifrarString(userJson);

            List<Claim> claims = new()
            {
                new Claim("UserData", userDataCifrada)
            };

            JwtSecurityToken token = new(
                claims: claims,
                issuer: this.helper.Issuer,
                audience: this.helper.Audience,
                signingCredentials: credentials,
                expires: DateTime.UtcNow.AddMinutes(60),
                notBefore: DateTime.UtcNow
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
