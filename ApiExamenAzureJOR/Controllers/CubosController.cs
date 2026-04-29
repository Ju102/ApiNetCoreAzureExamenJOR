using ApiExamenAzureJOR.Models;
using ApiExamenAzureJOR.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiExamenAzureJOR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CubosController : ControllerBase
    {
        private readonly CubosRepository repo;
        private string blobUrl;

        public CubosController(CubosRepository repo, IConfiguration config)
        {
            this.repo = repo;
            blobUrl = config["AzureStorage:StorageUri"];
        }

        [HttpGet]
        public async Task<ActionResult<List<Cubo>>> Get()
        {
            List<Cubo> cubos = await this.repo.GetCubosAsync();

            foreach (Cubo cubo in cubos)
            {
                cubo.Imagen = blobUrl + "cubos/" + cubo.Imagen;
            }

            return Ok(cubos);
        }

        [HttpGet]
        [Route("[action]/{id:int}")]
        public async Task<ActionResult<Cubo>> Get(int id)
        {
            Cubo cubo = await this.repo.FindCuboByIdAsync(id);

            return Ok(cubo);
        }

        [HttpGet]
        [Route("[action]/{marca}")]
        public async Task<ActionResult<List<Cubo>>> GetByMarca(string marca)
        {
            List<Cubo> cubos = await this.repo.GetCubosByMarcaAsync(marca);

            return Ok(cubos);
        }
    }
}
