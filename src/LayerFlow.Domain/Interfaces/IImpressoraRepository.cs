using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Interfaces;

public interface IImpressoraRepository
{
    Task<IEnumerable<Impressora>> ListarAsync(Tecnologia? tecnologia, StatusImpressora? status, bool? ativa, CancellationToken cancellationToken = default);
    Task<Impressora?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> PossuiOrdensProducaoAsync(int id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Impressora impressora, CancellationToken cancellationToken = default);
    void Atualizar(Impressora impressora);
    void Remover(Impressora impressora);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
