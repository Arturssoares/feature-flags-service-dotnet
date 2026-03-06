using FluentValidation; using FeatureFlags.Aplicacao.Contratos;
namespace FeatureFlags.Aplicacao.Validacoes;
public class AvaliarFlagValidador : AbstractValidator<AvaliarFlagRequisicao>
{
    public AvaliarFlagValidador(){ RuleFor(x=>x.NomeFlag).NotEmpty().MaximumLength(100); RuleFor(x=>x.Ambiente).NotEmpty().MaximumLength(20); RuleFor(x=>x.UsuarioId).NotEmpty().MaximumLength(100); }
}
