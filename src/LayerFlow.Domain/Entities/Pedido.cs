using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Pedido
{
    private static readonly Dictionary<StatusPedido, StatusPedido[]> TransicoesPermitidas = new()
    {
        [StatusPedido.Recebido] = [StatusPedido.Orcado, StatusPedido.Cancelado],
        [StatusPedido.Orcado] = [StatusPedido.Orcado, StatusPedido.Aprovado, StatusPedido.Recusado, StatusPedido.Cancelado],
        [StatusPedido.Aprovado] = [StatusPedido.EmProducao, StatusPedido.Cancelado],
        [StatusPedido.EmProducao] = [StatusPedido.Pronto],
        [StatusPedido.Pronto] = [StatusPedido.Enviado],
        [StatusPedido.Enviado] = [StatusPedido.Entregue],
        [StatusPedido.Entregue] = [],
        [StatusPedido.Recusado] = [],
        [StatusPedido.Cancelado] = []
    };

    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string? CodigoExterno { get; set; }
    public OrigemPedido Origem { get; set; }
    public int ClienteId { get; set; }
    public StatusPedido Status { get; private set; } = StatusPedido.Recebido;
    public TipoEntrega TipoEntrega { get; set; }
    public string? Observacoes { get; set; }
    public string? MotivoCancelamento { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

    public Cliente? Cliente { get; set; }
    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public Orcamento? Orcamento { get; set; }
    public Entrega? Entrega { get; set; }
    public ICollection<HistoricoStatusPedido> Historicos { get; set; } = new List<HistoricoStatusPedido>();

    public bool PodeTransicionarPara(StatusPedido novoStatus)
    {
        return TransicoesPermitidas.TryGetValue(Status, out var permitidos)
            && permitidos.Contains(novoStatus);
    }

    public void AlterarStatus(StatusPedido novoStatus, string usuario, string? observacao = null)
    {
        if (!PodeTransicionarPara(novoStatus))
            throw new InvalidOperationException($"Transição de status inválida: de '{Status}' para '{novoStatus}'.");

        if (novoStatus == StatusPedido.Cancelado)
        {
            if (string.IsNullOrWhiteSpace(observacao))
                throw new InvalidOperationException("O motivo é obrigatório para cancelar o pedido.");

            MotivoCancelamento = observacao;
        }

        var statusAnterior = Status;
        Status = novoStatus;
        DataAtualizacao = DateTime.UtcNow;

        Historicos.Add(new HistoricoStatusPedido
        {
            PedidoId = Id,
            StatusAnterior = statusAnterior,
            StatusNovo = novoStatus,
            Data = DataAtualizacao,
            Usuario = string.IsNullOrWhiteSpace(usuario) ? "Sistema" : usuario,
            Observacao = observacao
        });
    }

    public void RegistrarCriacaoNoHistorico(string usuario, string? observacao = null)
    {
        Historicos.Add(new HistoricoStatusPedido
        {
            PedidoId = Id,
            StatusAnterior = null,
            StatusNovo = Status,
            Data = DataCriacao,
            Usuario = string.IsNullOrWhiteSpace(usuario) ? "Sistema" : usuario,
            Observacao = observacao ?? "Pedido registrado"
        });
    }
}
