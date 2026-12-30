using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Interfaces;

public interface IMaterialRepository
{
    Task<IEnumerable<Material>> ListarAsync(TipoMaterial? tipo, bool? ativo, CancellationToken cancellationToken = default);
    Task<Material?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Material?> ObterPorSkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<IEnumerable<Material>> ListarEstoqueBaixoAsync(CancellationToken cancellationToken = default);
    Task<bool> PossuiVinculosAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MovimentacaoEstoque>> ListarMovimentacoesAsync(int materialId, DateTime? dataInicio, DateTime? dataFim, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Material material, CancellationToken cancellationToken = default);
    Task AdicionarMovimentacaoAsync(MovimentacaoEstoque movimentacao, CancellationToken cancellationToken = default);
    void Atualizar(Material material);
    void Remover(Material material);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
