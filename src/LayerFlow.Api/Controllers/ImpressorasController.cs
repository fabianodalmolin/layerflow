using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;
using LayerFlow.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LayerFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImpressorasController : ControllerBase
{
    private readonly IImpressoraService _impressoraService;

    public ImpressorasController(IImpressoraService impressoraService)
    {
        _impressoraService = impressoraService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ImpressoraResponse>>> Listar(
        [FromQuery] Tecnologia? tecnologia,
        [FromQuery] StatusImpressora? status,
        [FromQuery] bool? ativa,
        CancellationToken cancellationToken)
    {
        var impressoras = await _impressoraService.ListarAsync(tecnologia, status, ativa, cancellationToken);
        return Ok(impressoras);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ImpressoraResponse>> ObterPorId(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var impressora = await _impressoraService.ObterPorIdAsync(id, cancellationToken);
            return Ok(impressora);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ImpressoraResponse>> Criar(
        [FromBody] CriarImpressoraRequest request,
        CancellationToken cancellationToken)
    {
        var criada = await _impressoraService.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ImpressoraResponse>> Atualizar(
        int id,
        [FromBody] AtualizarImpressoraRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var atualizada = await _impressoraService.AtualizarAsync(id, request, cancellationToken);
            return Ok(atualizada);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ImpressoraResponse>> AlterarStatus(
        int id,
        [FromBody] AlterarStatusImpressoraRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var atualizada = await _impressoraService.AlterarStatusAsync(id, request, cancellationToken);
            return Ok(atualizada);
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
            await _impressoraService.RemoverAsync(id, cancellationToken);
            return NoContent();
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
}
