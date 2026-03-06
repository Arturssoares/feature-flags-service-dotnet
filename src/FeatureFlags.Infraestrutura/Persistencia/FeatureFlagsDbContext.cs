using Microsoft.EntityFrameworkCore; using FeatureFlags.Dominio.Entidades;
namespace FeatureFlags.Infraestrutura.Persistencia;
public class FeatureFlagsDbContext : DbContext
{
    public FeatureFlagsDbContext(DbContextOptions<FeatureFlagsDbContext> options) : base(options) { }
    public DbSet<FeatureFlag> Flags => Set<FeatureFlag>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FeatureFlag>(b => {
            b.HasKey(x => x.Id);
            b.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            b.Property(x => x.Descricao).HasMaxLength(300).IsRequired();
            b.Property(x => x.Ambiente).HasMaxLength(20).IsRequired();
            b.HasIndex(x => new { x.Nome, x.Ambiente }).IsUnique();
        });
    }
}
