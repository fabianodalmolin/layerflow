using LayerFlow.Application.DTOs;
using LayerFlow.Domain.Enums;

namespace LayerFlow.Application.Interfaces;

public interface IMaterialService
{
    Task<IEnumerable<MaterialResponse>> ListarAsync(TipoMaterial? tipo, bool? ativo, CancellationToken cancellationToken = default);
    Task<MaterialResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<MaterialResponse> CriarAsync(CriarMaterialRequest request, CancellationToken cancellationToken = default);
    Task<MaterialResponse> AtualizarAsync(int id, AtualizarMaterialRequest request, CancellationToken cancellationToken = default);
    Task RemoverAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MaterialEstoqueBaixoResponse>> ListarEstoqueBaixoAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<MovimentacaoEstoqueResponse>> ListarMovimentacoesAsync(int materialId, DateTime? dataInicio, DateTime? dataFim, CancellationToken cancellationToken = default);
    Task<MovimentacaoEstoqueResponse> MovimentarEstoqueAsync(int materialId, MovimentarEstoqueRequest request, CancellationToken cancellationToken = default);
}
