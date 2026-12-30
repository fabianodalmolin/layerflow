using System.ComponentModel.DataAnnotations;
using LayerFlow.Domain.Enums;

namespace LayerFlow.Application.DTOs;

public record CriarMaterialRequest(
    [Required(ErrorMessage = "O SKU é obrigatório.")]
    [MaxLength(50)]
    string Sku,

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(120)]
    string Nome,

    [Required(ErrorMessage = "O tipo do material é obrigatório.")]
    TipoMaterial Tipo,

    [Required(ErrorMessage = "A cor é obrigatória.")]
    [MaxLength(50)]
    string Cor,

    [Required(ErrorMessage = "A marca é obrigatória.")]
    [MaxLength(80)]
    string Marca,

    [Range(0.01, double.MaxValue, ErrorMessage = "O custo por kg deve ser maior que zero.")]
    decimal CustoPorKg,

    [Range(0.01, double.MaxValue, ErrorMessage = "O estoque mínimo deve ser maior que zero.")]
    decimal EstoqueMinimoGramas
);

public record AtualizarMaterialRequest(
    [Required(ErrorMessage = "O SKU é obrigatório.")]
    [MaxLength(50)]
    string Sku,

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(120)]
    string Nome,

    [Required(ErrorMessage = "O tipo do material é obrigatório.")]
    TipoMaterial Tipo,

    [Required(ErrorMessage = "A cor é obrigatória.")]
    [MaxLength(50)]
    string Cor,

    [Required(ErrorMessage = "A marca é obrigatória.")]
    [MaxLength(80)]
    string Marca,

    [Range(0.01, double.MaxValue, ErrorMessage = "O custo por kg deve ser maior que zero.")]
    decimal CustoPorKg,

    [Range(0.01, double.MaxValue, ErrorMessage = "O estoque mínimo deve ser maior que zero.")]
    decimal EstoqueMinimoGramas,

    bool Ativo
);

public record MaterialResponse(
    int Id,
    string Sku,
    string Nome,
    TipoMaterial Tipo,
    string Cor,
    string Marca,
    decimal CustoPorKg,
    decimal EstoqueGramas,
    decimal EstoqueMinimoGramas,
    bool Ativo,
    bool EstoqueBaixo
);

public record MovimentarEstoqueRequest(
    [Required(ErrorMessage = "O tipo de movimentação é obrigatório.")]
    TipoMovimentacao Tipo,

    decimal QuantidadeGramas,

    [MaxLength(250)]
    string? Motivo,

    [MaxLength(100)]
    string? DocumentoReferencia
);

public record MovimentacaoEstoqueResponse(
    int Id,
    int MaterialId,
    TipoMovimentacao Tipo,
    decimal QuantidadeGramas,
    decimal SaldoApos,
    string? Motivo,
    string? DocumentoReferencia,
    DateTime Data
);

public record MaterialEstoqueBaixoResponse(
    int Id,
    string Sku,
    string Nome,
    TipoMaterial Tipo,
    string Cor,
    decimal EstoqueGramas,
    decimal EstoqueMinimoGramas,
    decimal QuantidadeFaltante
);
