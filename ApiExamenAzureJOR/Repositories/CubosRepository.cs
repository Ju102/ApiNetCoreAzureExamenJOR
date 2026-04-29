using ApiExamenAzureJOR.Data;
using ApiExamenAzureJOR.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiExamenAzureJOR.Repositories
{
    public class CubosRepository
    {
        private readonly AppDbContext context;

        public CubosRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            return await this.context.Cubos.ToListAsync();
        }

        public async Task<Cubo> FindCuboByIdAsync(int idCubo)
        {
            return await this.context.Cubos.FirstOrDefaultAsync(c => c.IdCubo == idCubo);
        }

        public async Task<List<Cubo>> GetCubosByMarcaAsync(string marca)
        {
            return await this.context.Cubos.Where(c => c.Marca == marca).ToListAsync();
        }
    }
}
