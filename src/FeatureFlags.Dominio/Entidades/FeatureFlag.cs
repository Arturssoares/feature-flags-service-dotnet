namespace FeatureFlags.Dominio.Entidades;
public class FeatureFlag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Ambiente { get; set; } = string.Empty;
    public bool AtivaGlobalmente { get; set; }
    public int PercentualRollout { get; set; }
    public string UsuariosPermitidosCsv { get; set; } = string.Empty;
    public string UsuariosBloqueadosCsv { get; set; } = string.Empty;
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEmUtc { get; set; }
    public IEnumerable<string> UsuariosPermitidos() => (UsuariosPermitidosCsv ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    public IEnumerable<string> UsuariosBloqueados() => (UsuariosBloqueadosCsv ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    public void Atualizar(string descricao, bool ativaGlobalmente, int percentualRollout, List<string> permitidos, List<string> bloqueados)
    {
        Descricao = descricao;
        AtivaGlobalmente = ativaGlobalmente;
        PercentualRollout = percentualRollout;
        UsuariosPermitidosCsv = string.Join(",", permitidos ?? []);
        UsuariosBloqueadosCsv = string.Join(",", bloqueados ?? []);
        AtualizadoEmUtc = DateTime.UtcNow;
    }
}
