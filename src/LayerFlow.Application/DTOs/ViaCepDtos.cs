namespace LayerFlow.Application.DTOs;

public record EnderecoCepResponse(
    string Cep,
    string Logradouro,
    string Complemento,
    string Bairro,
    string Cidade,
    string Uf
);
