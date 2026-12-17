using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class HistoricoStatusPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }

    public StatusPedido? StatusAnterior { get; set; }
    public StatusPedido StatusNovo { get; set; }

    public DateTime Data { get; set; } = DateTime.UtcNow;
    public string Usuario { get; set; } = string.Empty;
    public string? Observacao { get; set; }

    public Pedido? Pedido { get; set; }
}
