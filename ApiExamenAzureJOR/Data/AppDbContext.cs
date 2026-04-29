using ApiExamenAzureJOR.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiExamenAzureJOR.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
