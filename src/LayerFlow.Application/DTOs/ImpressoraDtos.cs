using System.ComponentModel.DataAnnotations;
using LayerFlow.Domain.Enums;

namespace LayerFlow.Application.DTOs;

public record CriarImpressoraRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    string Nome,

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    [MaxLength(100)]
    string Modelo,

    [Required(ErrorMessage = "A tecnologia é obrigatória.")]
    Tecnologia Tecnologia
);

public record AtualizarImpressoraRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    string Nome,

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    [MaxLength(100)]
    string Modelo,

    [Required(ErrorMessage = "A tecnologia é obrigatória.")]
    Tecnologia Tecnologia,

    bool Ativa
);

public record AlterarStatusImpressoraRequest(
    [Required(ErrorMessage = "O status é obrigatório.")]
    StatusImpressora Status
);

public record ImpressoraResponse(
    int Id,
    string Nome,
    string Modelo,
    Tecnologia Tecnologia,
    StatusImpressora Status,
    bool Ativa
);
