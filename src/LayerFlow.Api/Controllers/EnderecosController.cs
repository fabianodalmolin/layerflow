using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LayerFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnderecosController : ControllerBase
{
    private readonly IViaCepClient _viaCepClient;

    public EnderecosController(IViaCepClient viaCepClient)
    {
        _viaCepClient = viaCepClient;
    }

    [HttpGet("{cep}")]
    public async Task<ActionResult<EnderecoCepResponse>> ConsultarCep(
        string cep,
        CancellationToken cancellationToken)
    {
        try
        {
            var endereco = await _viaCepClient.ConsultarCepAsync(cep, cancellationToken);
            return Ok(endereco);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (TimeoutException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { erro = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { erro = ex.Message });
        }
    }
}
