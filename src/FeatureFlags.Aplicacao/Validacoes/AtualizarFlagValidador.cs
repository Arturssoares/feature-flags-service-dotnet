using FluentValidation; using FeatureFlags.Aplicacao.Contratos;
namespace FeatureFlags.Aplicacao.Validacoes;
public class AtualizarFlagValidador : AbstractValidator<AtualizarFlagRequisicao>
{
    public AtualizarFlagValidador(){ RuleFor(x=>x.Descricao).NotEmpty().MaximumLength(300); RuleFor(x=>x.PercentualRollout).InclusiveBetween(0,100); }
}
