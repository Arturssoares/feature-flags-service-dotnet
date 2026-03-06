using FeatureFlags.Aplicacao.Abstracoes; using FeatureFlags.Dominio.Entidades;
namespace FeatureFlags.Infraestrutura.Cache;
public class CacheFlagsMemoria : ICacheFlags
{
    private static readonly Dictionary<string,(FeatureFlag Flag,DateTime ExpiraEmUtc)> _cache = new();
    public Task<FeatureFlag?> ObterAsync(string chave, CancellationToken ct){ lock(_cache){ if(_cache.TryGetValue(chave, out var item) && item.ExpiraEmUtc > DateTime.UtcNow) return Task.FromResult<FeatureFlag?>(item.Flag); _cache.Remove(chave); return Task.FromResult<FeatureFlag?>(null);} }
    public Task GravarAsync(string chave, FeatureFlag flag, TimeSpan ttl, CancellationToken ct){ lock(_cache){ _cache[chave] = (flag, DateTime.UtcNow.Add(ttl)); return Task.CompletedTask; } }
    public Task RemoverAsync(string chave, CancellationToken ct){ lock(_cache){ _cache.Remove(chave); return Task.CompletedTask; } }
    public Task LimparAsync(CancellationToken ct){ lock(_cache){ _cache.Clear(); return Task.CompletedTask; } }
}
