using FeatureFlags.Aplicacao.Servicos; using FeatureFlags.Dominio.Entidades; using Xunit;
public class MotorRegrasFlagsTests
{
    [Fact]
    public void DeveHabilitarUsuarioPermitido(){ var motor = new MotorRegrasFlags(); var flag = new FeatureFlag{ Nome = "CheckoutNovo", Ambiente = "prod", AtivaGlobalmente = false, PercentualRollout = 0, UsuariosPermitidosCsv = "u1,u2" }; var (habilitada, _) = motor.Avaliar(flag, "u1"); Assert.True(habilitada); }
    [Fact]
    public void DeveBloquearUsuarioDaBlockList(){ var motor = new MotorRegrasFlags(); var flag = new FeatureFlag{ Nome = "CheckoutNovo", Ambiente = "prod", AtivaGlobalmente = true, PercentualRollout = 100, UsuariosBloqueadosCsv = "u9" }; var (habilitada, _) = motor.Avaliar(flag, "u9"); Assert.False(habilitada); }
}
