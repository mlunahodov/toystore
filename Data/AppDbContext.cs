using ToyStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ToyStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Brinquedo> Brinquedos => Set<Brinquedo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Brinquedo>(e =>
            {
                e.HasKey(b => b.Id_brinquedo);
                e.Property(b => b.Nome_brinquedo).HasMaxLength(150).IsRequired();
                e.Property(b => b.Tipo_brinquedo).HasMaxLength(100).IsRequired();
                e.Property(b => b.Classificacao).HasMaxLength(50).IsRequired();
                e.Property(b => b.Tamanho).HasMaxLength(50).IsRequired();
                e.Property(b => b.Preco).HasPrecision(10, 2);
            });
        }
    }
}
