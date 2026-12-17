using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class MovimentacaoEstoque
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material? Material { get; set; }
    public TipoMovimentacao Tipo { get; set; }
    public decimal QuantidadeGramas { get; set; }
    public decimal SaldoApos { get; set; }
    public string? Motivo { get; set; }
    public string? DocumentoReferencia { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
}
