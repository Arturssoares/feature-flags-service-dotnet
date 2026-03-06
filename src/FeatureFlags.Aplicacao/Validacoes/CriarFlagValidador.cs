using FluentValidation; using FeatureFlags.Aplicacao.Contratos;
namespace FeatureFlags.Aplicacao.Validacoes;
public class CriarFlagValidador : AbstractValidator<CriarFlagRequisicao>
{
    public CriarFlagValidador(){ RuleFor(x=>x.Nome).NotEmpty().MaximumLength(100); RuleFor(x=>x.Descricao).NotEmpty().MaximumLength(300); RuleFor(x=>x.Ambiente).NotEmpty().MaximumLength(20); RuleFor(x=>x.PercentualRollout).InclusiveBetween(0,100); }
}
