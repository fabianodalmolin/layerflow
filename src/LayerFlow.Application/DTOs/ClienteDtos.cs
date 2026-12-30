using System.ComponentModel.DataAnnotations;

namespace LayerFlow.Application.DTOs;

public record CriarClienteRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(150)]
    string Nome,

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail em formato válido.")]
    [MaxLength(150)]
    string Email,

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [MaxLength(20)]
    string Telefone,

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [MaxLength(10)]
    string Cep,

    [Required(ErrorMessage = "O número é obrigatório.")]
    [MaxLength(20)]
    string Numero,

    [MaxLength(100)]
    string? Complemento
);

public record AtualizarClienteRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(150)]
    string Nome,

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail em formato válido.")]
    [MaxLength(150)]
    string Email,

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [MaxLength(20)]
    string Telefone,

    [Required(ErrorMessage = "O CEP é obrigatório.")]
    [MaxLength(10)]
    string Cep,

    [Required(ErrorMessage = "O número é obrigatório.")]
    [MaxLength(20)]
    string Numero,

    [MaxLength(100)]
    string? Complemento
);

public record ClienteResponse(
    int Id,
    string Nome,
    string Email,
    string Telefone,
    string Cep,
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Uf,
    DateTime DataCadastro
);

public record PaginacaoResponse<T>(
    IEnumerable<T> Itens,
    int PaginaAtual,
    int TamanhoPagina,
    int TotalRegistros,
    int TotalPaginas
);
