using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;

namespace LayerFlow.Infrastructure.ExternalServices;

public class ViaCepClient : IViaCepClient
{
    private readonly HttpClient _httpClient;

    public ViaCepClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<EnderecoCepResponse> ConsultarCepAsync(string cep, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(cep))
            throw new ArgumentException("CEP inválido. Informe 8 dígitos numéricos (ex.: 88036-000 ou 88036000).");

        var cepLimpo = cep.Trim();
        if (!Regex.IsMatch(cepLimpo, @"^\d{5}-?\d{3}$"))
            throw new ArgumentException("CEP inválido. Informe 8 dígitos numéricos (ex.: 88036-000 ou 88036000).");

        var cepNumerico = cepLimpo.Replace("-", "");

        ViaCepApiResponse? resultado;
        try
        {
            using var response = await _httpClient.GetAsync($"{cepNumerico}/json/", cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"ViaCEP retornou status {(int)response.StatusCode}.");

            resultado = await response.Content.ReadFromJsonAsync<ViaCepApiResponse>(cancellationToken: cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("Tempo limite excedido ao consultar o serviço ViaCEP.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new HttpRequestException("Serviço ViaCEP indisponível no momento. Tente novamente em instantes.", ex);
        }

        if (resultado is null || resultado.Erro)
            throw new KeyNotFoundException($"CEP '{cepLimpo}' não encontrado.");

        return new EnderecoCepResponse(
            resultado.Cep ?? cepNumerico,
            resultado.Logradouro ?? string.Empty,
            resultado.Complemento ?? string.Empty,
            resultado.Bairro ?? string.Empty,
            resultado.Localidade ?? string.Empty,
            resultado.Uf ?? string.Empty
        );
    }

    private sealed class ViaCepApiResponse
    {
        [JsonPropertyName("cep")]
        public string? Cep { get; set; }

        [JsonPropertyName("logradouro")]
        public string? Logradouro { get; set; }

        [JsonPropertyName("complemento")]
        public string? Complemento { get; set; }

        [JsonPropertyName("bairro")]
        public string? Bairro { get; set; }

        [JsonPropertyName("localidade")]
        public string? Localidade { get; set; }

        [JsonPropertyName("uf")]
        public string? Uf { get; set; }

        [JsonPropertyName("erro")]
        public bool Erro { get; set; }
    }
}
