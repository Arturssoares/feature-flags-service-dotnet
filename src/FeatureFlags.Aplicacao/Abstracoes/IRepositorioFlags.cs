using FeatureFlags.Dominio.Entidades;
namespace FeatureFlags.Aplicacao.Abstracoes;
public interface IRepositorioFlags
{
    Task AdicionarAsync(FeatureFlag flag, CancellationToken ct);
    Task<FeatureFlag?> ObterPorIdAsync(Guid id, CancellationToken ct);
    Task<FeatureFlag?> ObterPorNomeAmbienteAsync(string nome,string ambiente, CancellationToken ct);
    Task<List<FeatureFlag>> ListarAsync(CancellationToken ct);
    Task RemoverAsync(FeatureFlag flag, CancellationToken ct);
    Task SalvarAsync(CancellationToken ct);
}
