using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Orcamento
{
    public int Id { get; set; }
    public int PedidoId { get; set; }

    public decimal CustoMaterial { get; set; }
    public decimal CustoEnergia { get; set; }
    public decimal CustoMaquina { get; set; }
    public decimal CustoMaoDeObra { get; set; }
    public decimal CustoTotal { get; set; }

    public decimal ValorPecas { get; set; }
    public decimal ValorFrete { get; set; }
    public decimal ValorTotal { get; set; }

    public StatusOrcamento Status { get; set; } = StatusOrcamento.Pendente;
    public DateTime DataGeracao { get; set; } = DateTime.UtcNow;
    public DateTime DataValidade { get; set; }
    public string? MotivoRecusa { get; set; }

    public Pedido? Pedido { get; set; }

    public bool EstaDentroDaValidade(DateTime dataReferencia) => dataReferencia <= DataValidade;
}
