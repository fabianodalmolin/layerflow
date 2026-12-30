using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;
using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using LayerFlow.Domain.Interfaces;

namespace LayerFlow.Application.Services;

public class ImpressoraService : IImpressoraService
{
    private readonly IImpressoraRepository _repository;

    public ImpressoraService(IImpressoraRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ImpressoraResponse>> ListarAsync(
        Tecnologia? tecnologia,
        StatusImpressora? status,
        bool? ativa,
        CancellationToken cancellationToken = default)
    {
        var impressoras = await _repository.ListarAsync(tecnologia, status, ativa, cancellationToken);
        return impressoras.Select(MapearParaResponse);
    }

    public async Task<ImpressoraResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var impressora = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Impressora com Id {id} não encontrada.");

        return MapearParaResponse(impressora);
    }

    public async Task<ImpressoraResponse> CriarAsync(
        CriarImpressoraRequest request,
        CancellationToken cancellationToken = default)
    {
        var impressora = new Impressora
        {
            Nome = request.Nome.Trim(),
            Modelo = request.Modelo.Trim(),
            Tecnologia = request.Tecnologia,
            Status = StatusImpressora.Disponivel,
            Ativa = true
        };

        await _repository.AdicionarAsync(impressora, cancellationToken);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(impressora);
    }

    public async Task<ImpressoraResponse> AtualizarAsync(
        int id,
        AtualizarImpressoraRequest request,
        CancellationToken cancellationToken = default)
    {
        var impressora = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Impressora com Id {id} não encontrada.");

        impressora.Nome = request.Nome.Trim();
        impressora.Modelo = request.Modelo.Trim();
        impressora.Tecnologia = request.Tecnologia;
        impressora.Ativa = request.Ativa;

        _repository.Atualizar(impressora);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(impressora);
    }

    public async Task<ImpressoraResponse> AlterarStatusAsync(
        int id,
        AlterarStatusImpressoraRequest request,
        CancellationToken cancellationToken = default)
    {
        var impressora = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Impressora com Id {id} não encontrada.");

        impressora.AlterarStatusManual(request.Status);

        _repository.Atualizar(impressora);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(impressora);
    }

    public async Task RemoverAsync(int id, CancellationToken cancellationToken = default)
    {
        var impressora = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Impressora com Id {id} não encontrada.");

        if (impressora.Status == StatusImpressora.Imprimindo)
            throw new InvalidOperationException("Não é possível remover uma impressora que está imprimindo.");

        var possuiOrdens = await _repository.PossuiOrdensProducaoAsync(id, cancellationToken);
        if (possuiOrdens)
        {
            impressora.Ativa = false;
            _repository.Atualizar(impressora);
        }
        else
        {
            _repository.Remover(impressora);
        }

        await _repository.SalvarAlteracoesAsync(cancellationToken);
    }

    private static ImpressoraResponse MapearParaResponse(Impressora impressora) => new(
        impressora.Id,
        impressora.Nome,
        impressora.Modelo,
        impressora.Tecnologia,
        impressora.Status,
        impressora.Ativa
    );
}
