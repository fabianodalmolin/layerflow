using LayerFlow.Domain.Entities;

namespace LayerFlow.Domain.Interfaces;

public interface IClienteRepository
{
    Task<(IEnumerable<Cliente> Itens, int TotalRegistros)> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default);
    Task<Cliente?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Cliente?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> PossuiPedidosAsync(int id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default);
    void Atualizar(Cliente cliente);
    void Remover(Cliente cliente);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
