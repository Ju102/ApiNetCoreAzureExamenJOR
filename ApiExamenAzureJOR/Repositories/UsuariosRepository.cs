using ApiExamenAzureJOR.Data;
using ApiExamenAzureJOR.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ApiExamenAzureJOR.Repositories
{
    public class UsuariosRepository
    {
        private readonly AppDbContext context;

        public UsuariosRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Usuario> GetUsuarioByIdAsync(int id)
        {
            return await this.context.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        public async Task<Usuario> GetUsuarioByEmailPasswordAsync(string email, string password)
        {
            return await this.context.Usuarios.FirstOrDefaultAsync(u => u.Email == email && u.Pass == password);
        }

        public async Task InsertUsuarioAsync(Usuario usuario)
        {
            int maxId = await this.context.Usuarios.MaxAsync(u => (int?)u.IdUsuario ?? 0);
            usuario.IdUsuario = maxId + 1;

            await this.context.Usuarios.AddAsync(usuario);
            await this.context.SaveChangesAsync();
        }
    }
}
