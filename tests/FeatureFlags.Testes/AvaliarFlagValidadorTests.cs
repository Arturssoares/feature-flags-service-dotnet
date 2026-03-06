using FeatureFlags.Aplicacao.Contratos; using FeatureFlags.Aplicacao.Validacoes; using Xunit;
public class AvaliarFlagValidadorTests
{
    [Fact]
    public void DeveFalharQuandoUsuarioIdVazio(){ var validator = new AvaliarFlagValidador(); var req = new AvaliarFlagRequisicao("CheckoutNovo","prod",""); var result = validator.Validate(req); Assert.False(result.IsValid); }
}
