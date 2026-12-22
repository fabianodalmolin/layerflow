using LayerFlow.Application.Options;
using LayerFlow.Domain.Entities;
using Microsoft.Extensions.Options;

namespace LayerFlow.Application.Services;

public class CalculadoraOrcamento
{
    private readonly PrecificacaoOptions _options;

    public CalculadoraOrcamento(IOptions<PrecificacaoOptions> options)
    {
        _options = options.Value;
    }
}
