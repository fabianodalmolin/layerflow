using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;
using LayerFlow.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LayerFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MateriaisController : ControllerBase
{
    private readonly IMaterialService _materialService;

    public MateriaisController(IMaterialService materialService)
    {
        _materialService = materialService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialResponse>>> Listar(
        [FromQuery] TipoMaterial? tipo,
        [FromQuery] bool? ativo,
        CancellationToken cancellationToken)
    {
        var materiais = await _materialService.ListarAsync(tipo, ativo, cancellationToken);
        return Ok(materiais);
    }

    [HttpGet("estoque-baixo")]
    public async Task<ActionResult<IEnumerable<MaterialEstoqueBaixoResponse>>> ListarEstoqueBaixo(
        CancellationToken cancellationToken)
    {
        var materiais = await _materialService.ListarEstoqueBaixoAsync(cancellationToken);
        return Ok(materiais);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaterialResponse>> ObterPorId(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var material = await _materialService.ObterPorIdAsync(id, cancellationToken);
            return Ok(material);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<MaterialResponse>> Criar(
        [FromBody] CriarMaterialRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var criado = await _materialService.CriarAsync(request, cancellationToken);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialResponse>> Atualizar(
        int id,
        [FromBody] AtualizarMaterialRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var atualizado = await _materialService.AtualizarAsync(id, request, cancellationToken);
            return Ok(atualizado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _materialService.RemoverAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpGet("{id:int}/movimentacoes")]
    public async Task<ActionResult<IEnumerable<MovimentacaoEstoqueResponse>>> ListarMovimentacoes(
        int id,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        CancellationToken cancellationToken)
    {
        try
        {
            var movimentacoes = await _materialService.ListarMovimentacoesAsync(
                id, dataInicio, dataFim, cancellationToken);
            return Ok(movimentacoes);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPost("{id:int}/movimentacoes")]
    public async Task<ActionResult<MovimentacaoEstoqueResponse>> MovimentarEstoque(
        int id,
        [FromBody] MovimentarEstoqueRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var movimentacao = await _materialService.MovimentarEstoqueAsync(id, request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, movimentacao);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }
}
