using LayerFlow.Application.DTOs;

namespace LayerFlow.Application.Interfaces;

public interface IViaCepClient
{
    Task<EnderecoCepResponse> ConsultarCepAsync(string cep, CancellationToken cancellationToken = default);
}
