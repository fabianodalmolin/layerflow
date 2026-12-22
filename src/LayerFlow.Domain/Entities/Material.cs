using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Material
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public TipoMaterial Tipo { get; set; }
    public string Cor { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public decimal CustoPorKg { get; set; }
    public decimal EstoqueGramas { get; private set; }
    public decimal EstoqueMinimoGramas { get; set; }
    public bool Ativo { get; set; } = true;

    public ICollection<MovimentacaoEstoque> Movimentacoes { get; set; } = new List<MovimentacaoEstoque>();
    public ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();

    public bool EstaComEstoqueBaixo() => EstoqueGramas <= EstoqueMinimoGramas;

    public MovimentacaoEstoque RegistrarMovimentacao(
        TipoMovimentacao tipo,
        decimal quantidadeGramas,
        string? motivo = null,
        string? documentoReferencia = null)
    {
        if (quantidadeGramas <= 0)
            throw new InvalidOperationException("A quantidade em gramas deve ser maior que zero.");

        var novoSaldo = tipo switch
        {
            TipoMovimentacao.Entrada => EstoqueGramas + quantidadeGramas,
            TipoMovimentacao.Saida => EstoqueGramas - quantidadeGramas,
            TipoMovimentacao.Ajuste => EstoqueGramas + quantidadeGramas,
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), "Tipo de movimentação inválido.")
        };

        if (novoSaldo < 0)
            throw new InvalidOperationException("O saldo de estoque do material não pode ficar negativo.");

        EstoqueGramas = novoSaldo;

        var movimentacao = new MovimentacaoEstoque
        {
            MaterialId = Id,
            Tipo = tipo,
            QuantidadeGramas = quantidadeGramas,
            SaldoApos = EstoqueGramas,
            Motivo = motivo,
            DocumentoReferencia = documentoReferencia,
            Data = DateTime.UtcNow
        };

        Movimentacoes.Add(movimentacao);
        return movimentacao;
    }

    public MovimentacaoEstoque RegistrarAjusteNegativo(decimal quantidadeGramas, string motivo)
    {
        if (quantidadeGramas <= 0)
            throw new InvalidOperationException("A quantidade em gramas deve ser maior que zero.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new InvalidOperationException("O motivo é obrigatório para ajustes de estoque.");

        var novoSaldo = EstoqueGramas - quantidadeGramas;

        if (novoSaldo < 0)
            throw new InvalidOperationException("O saldo de estoque do material não pode ficar negativo.");

        EstoqueGramas = novoSaldo;

        var movimentacao = new MovimentacaoEstoque
        {
            MaterialId = Id,
            Tipo = TipoMovimentacao.Ajuste,
            QuantidadeGramas = -quantidadeGramas,
            SaldoApos = EstoqueGramas,
            Motivo = motivo,
            Data = DateTime.UtcNow
        };

        Movimentacoes.Add(movimentacao);
        return movimentacao;
    }
}
