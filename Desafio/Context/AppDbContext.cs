using Microsoft.EntityFrameworkCore;
using Desafio.Entities;

namespace Desafio.Context
{
    public class AppDbContext : DbContext
    {
      
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public AppDbContext() { }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Investimentos> Investimentos { get; set; }
        public DbSet<Produto> Produto { get; set; }
        public DbSet<Simulacoes> Simulacoes { get; set; }
        public DbSet<Telemetria> Telemetria { get; set; }

     
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            if (!optionsBuilder.IsConfigured)
            {
                
                optionsBuilder.UseSqlite("Data Source=Api.db");
            }
        }
    }
}
