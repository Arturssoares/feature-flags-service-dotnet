using FeatureFlags.Dominio.Entidades;
namespace FeatureFlags.Aplicacao.Abstracoes;
public interface ICacheFlags
{
    Task<FeatureFlag?> ObterAsync(string chave, CancellationToken ct);
    Task GravarAsync(string chave, FeatureFlag flag, TimeSpan ttl, CancellationToken ct);
    Task RemoverAsync(string chave, CancellationToken ct);
    Task LimparAsync(CancellationToken ct);
}
