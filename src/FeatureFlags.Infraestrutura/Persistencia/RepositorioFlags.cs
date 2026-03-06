using Microsoft.EntityFrameworkCore; using FeatureFlags.Aplicacao.Abstracoes; using FeatureFlags.Dominio.Entidades;
namespace FeatureFlags.Infraestrutura.Persistencia;
public class RepositorioFlags : IRepositorioFlags
{
    private readonly FeatureFlagsDbContext _db; public RepositorioFlags(FeatureFlagsDbContext db)=> _db = db;
    public async Task AdicionarAsync(FeatureFlag flag, CancellationToken ct)=> await _db.Flags.AddAsync(flag, ct);
    public Task<FeatureFlag?> ObterPorIdAsync(Guid id, CancellationToken ct)=> _db.Flags.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<FeatureFlag?> ObterPorNomeAmbienteAsync(string nome,string ambiente, CancellationToken ct)=> _db.Flags.AsNoTracking().FirstOrDefaultAsync(x => x.Nome == nome && x.Ambiente == ambiente, ct);
    public Task<List<FeatureFlag>> ListarAsync(CancellationToken ct)=> _db.Flags.AsNoTracking().OrderBy(x => x.Nome).ToListAsync(ct);
    public Task RemoverAsync(FeatureFlag flag, CancellationToken ct){ _db.Flags.Remove(flag); return Task.CompletedTask; }
    public Task SalvarAsync(CancellationToken ct)=> _db.SaveChangesAsync(ct);
}
