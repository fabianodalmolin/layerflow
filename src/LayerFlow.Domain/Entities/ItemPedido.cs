namespace LayerFlow.Domain.Entities;

public class ItemPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int MaterialId { get; set; }

    public string NomePeca { get; set; } = string.Empty;
    public string? ArquivoModelo { get; set; }

    public int Quantidade { get; set; }
    public decimal PesoGramas { get; set; }
    public int TempoMinutos { get; set; }
    public int AcabamentoMinutos { get; set; }

    public decimal CustoUnitario { get; set; }
    public decimal PrecoUnitario { get; set; }

    public Pedido? Pedido { get; set; }
    public Material? Material { get; set; }
    public OrdemProducao? OrdemProducao { get; set; }
}
