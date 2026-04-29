using ApiExamenAzureJOR.Helpers;
using ApiExamenAzureJOR.Models;
using ApiExamenAzureJOR.Repositories;
using ApiExamenAzureJOR.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiExamenAzureJOR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuariosRepository repo;
        private readonly ServiceStorageBlobs service;

        public UsuariosController(UsuariosRepository repo, ServiceStorageBlobs service)
        {
            this.repo = repo;
            this.service = service;
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<Perfil>> Perfil()
        {
            Claim userClaim = User.Claims.FirstOrDefault(c => c.Type == "UserData");
            string userDataCifrado = userClaim.Value;

            string userDataJson = HelperCryptography.DescifrarString(userDataCifrado);
            Usuario usuario = JsonSerializer.Deserialize<Usuario>(userDataJson);

            string imagenUrl = this.service.GetBlobSasUri(usuario.Imagen);

            Perfil perfil = new Perfil()
            {
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Imagen = imagenUrl
            };

            return Ok(perfil);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> Post(CreateUserModel userModel)
        {
            string blobName = userModel.Imagen.FileName;
            using (Stream stream = userModel.Imagen.OpenReadStream())
            {
                await this.service.UploadBlobAsync(blobName, stream);
            }

            Usuario usuario = new Usuario()
            {
                Nombre = userModel.Nombre,
                Email = userModel.Email,
                Pass = userModel.Pass,
                Imagen = blobName
            };

            await this.repo.InsertUsuarioAsync(usuario);

            return Created();
        }
    }
}
