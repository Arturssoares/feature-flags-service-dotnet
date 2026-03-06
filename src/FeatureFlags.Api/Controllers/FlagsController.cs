using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using FeatureFlags.Aplicacao.Contratos; using FeatureFlags.Aplicacao.Servicos;
namespace FeatureFlags.Api.Controllers;
[ApiController]
[Authorize]
[Route("api/flags")]
public class FlagsController : ControllerBase
{
    private readonly FlagsServico _svc; public FlagsController(FlagsServico svc)=> _svc = svc;
    [HttpPost] public async Task<IActionResult> Criar([FromBody] CriarFlagRequisicao req, CancellationToken ct){ var id = await _svc.CriarAsync(req, ct); return CreatedAtAction(nameof(Listar), new { id }, new { id }); }
    [HttpGet] public async Task<IActionResult> Listar(CancellationToken ct){ var itens = await _svc.ListarAsync(ct); return Ok(itens); }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Atualizar(Guid id,[FromBody] AtualizarFlagRequisicao req, CancellationToken ct){ await _svc.AtualizarAsync(id, req, ct); return NoContent(); }
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Remover(Guid id, CancellationToken ct){ await _svc.RemoverAsync(id, ct); return NoContent(); }
    [HttpPost("avaliar")] public async Task<IActionResult> Avaliar([FromBody] AvaliarFlagRequisicao req, CancellationToken ct){ var resultado = await _svc.AvaliarAsync(req, ct); return Ok(resultado); }
    [HttpPost("cache/limpar")] public async Task<IActionResult> LimparCache(CancellationToken ct){ await _svc.LimparCacheAsync(ct); return Ok(new { mensagem = "Cache limpo com sucesso." }); }
}
