using LojaJogos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LojaJogos.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Jogo> Jogos => Set<Jogo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Nome)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(c => c.Descricao)
                  .HasMaxLength(300);
        });

        modelBuilder.Entity<Jogo>(entity =>
        {
            entity.HasKey(j => j.Id);

            entity.Property(j => j.Nome)
                  .IsRequired()
                  .HasMaxLength(150);

            entity.Property(j => j.Preco)
                  .HasPrecision(10, 2);

            entity.HasOne(j => j.Categoria)
                  .WithMany(c => c.Jogos)
                  .HasForeignKey(j => j.CategoriaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}