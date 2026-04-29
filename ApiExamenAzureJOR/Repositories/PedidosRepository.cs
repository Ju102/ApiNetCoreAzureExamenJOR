using ApiExamenAzureJOR.Data;
using ApiExamenAzureJOR.Models;
using Microsoft.EntityFrameworkCore;
namespace ApiExamenAzureJOR.Repositories
{
    public class PedidosRepository
    {
        private readonly AppDbContext context;

        public PedidosRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Pedido>> GetPedidosByIdUsuarioAsync(int idUsuario)
        {
            return await this.context.Pedidos.Where(p => p.IdUsuario == idUsuario).ToListAsync();
        }

        public async Task InsertPedidoAsync(Pedido pedido)
        {
            int maxId = await this.context.Pedidos.MaxAsync(p => (int?)p.IdPedido) ?? 0;

            pedido.IdPedido = maxId + 1;
            pedido.FechaPedido = DateTime.Now;

            await this.context.Pedidos.AddAsync(pedido);
            await this.context.SaveChangesAsync();
        }
    }
}
