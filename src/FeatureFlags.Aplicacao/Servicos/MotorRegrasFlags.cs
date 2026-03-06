using FeatureFlags.Dominio.Entidades;
namespace FeatureFlags.Aplicacao.Servicos;
public class MotorRegrasFlags
{
    public (bool habilitada,string motivo) Avaliar(FeatureFlag flag, string usuarioId)
    {
        if (flag.UsuariosBloqueados().Contains(usuarioId, StringComparer.OrdinalIgnoreCase)) return (false, "Usuário bloqueado explicitamente");
        if (flag.AtivaGlobalmente) return (true, "Flag ativa globalmente");
        if (flag.UsuariosPermitidos().Contains(usuarioId, StringComparer.OrdinalIgnoreCase)) return (true, "Usuário permitido explicitamente");
        if (flag.PercentualRollout <= 0) return (false, "Percentual de rollout igual a zero");
        var hash = Math.Abs(usuarioId.GetHashCode()) % 100;
        if (hash < flag.PercentualRollout) return (true, $"Usuário dentro do rollout percentual ({flag.PercentualRollout}%)");
        return (false, "Usuário fora do rollout percentual");
    }
}
