using ApiExamenAzureJOR.Helpers;
using ApiExamenAzureJOR.Models;
using ApiExamenAzureJOR.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiExamenAzureJOR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly PedidosRepository repo;

        public PedidosController(PedidosRepository repo)
        {
            this.repo = repo;
        }

        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<Pedido>>> Pedidos()
        {
            Claim userClaim = User.Claims.FirstOrDefault(c => c.Type == "UserData");
            string userDataCifrado = userClaim.Value;

            string userDataJson = HelperCryptography.DescifrarString(userDataCifrado);
            Usuario usuario = JsonSerializer.Deserialize<Usuario>(userDataJson);

            List<Pedido> pedidos = await this.repo.GetPedidosByIdUsuarioAsync(usuario.IdUsuario);

            return Ok(pedidos);
        }

        [Authorize]
        [HttpPost]
        [Route("[action]/{idcubo:int}")]
        public async Task<ActionResult> Post(int idcubo)
        {
            Claim userClaim = User.Claims.FirstOrDefault(c => c.Type == "UserData");
            string userDataCifrado = userClaim.Value;

            string userDataJson = HelperCryptography.DescifrarString(userDataCifrado);
            Usuario usuario = JsonSerializer.Deserialize<Usuario>(userDataJson);

            Pedido pedido = new Pedido()
            {
                IdCubo = idcubo
            };

            pedido.IdUsuario = usuario.IdUsuario;

            await this.repo.InsertPedidoAsync(pedido);

            return Created();
        }
    }
}
