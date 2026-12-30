using LayerFlow.Application.DTOs;
using LayerFlow.Domain.Enums;

namespace LayerFlow.Application.Interfaces;

public interface IImpressoraService
{
    Task<IEnumerable<ImpressoraResponse>> ListarAsync(
        Tecnologia? tecnologia,
        StatusImpressora? status,
        bool? ativa,
        CancellationToken cancellationToken = default);

    Task<ImpressoraResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ImpressoraResponse> CriarAsync(CriarImpressoraRequest request, CancellationToken cancellationToken = default);
    Task<ImpressoraResponse> AtualizarAsync(int id, AtualizarImpressoraRequest request, CancellationToken cancellationToken = default);
    Task<ImpressoraResponse> AlterarStatusAsync(int id, AlterarStatusImpressoraRequest request, CancellationToken cancellationToken = default);
    Task RemoverAsync(int id, CancellationToken cancellationToken = default);
}
