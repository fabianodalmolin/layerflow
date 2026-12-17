using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Entrega
{
    public int Id { get; set; }
    public int PedidoId { get; set; }

    public TipoEntrega Tipo { get; set; }
    public string Cep { get; set; } = string.Empty;
    public string EnderecoCompleto { get; set; } = string.Empty;
    public string? CodigoRastreio { get; set; }
    public decimal ValorFrete { get; set; }

    public DateTime DataEnvio { get; set; } = DateTime.UtcNow;
    public DateTime? DataEntrega { get; set; }
    public string? RecebidoPor { get; set; }

    public Pedido? Pedido { get; set; }
}
