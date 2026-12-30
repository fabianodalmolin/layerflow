using LayerFlow.Application.DTOs;

namespace LayerFlow.Application.Interfaces;

public interface IClienteService
{
    Task<PaginacaoResponse<ClienteResponse>> ListarPaginadoAsync(
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default);
    Task<ClienteResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ClienteResponse> CriarAsync(CriarClienteRequest request, CancellationToken cancellationToken = default);
    Task<ClienteResponse> AtualizarAsync(int id, AtualizarClienteRequest request, CancellationToken cancellationToken = default);
    Task RemoverAsync(int id, CancellationToken cancellationToken = default);
}
