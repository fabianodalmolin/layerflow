using LayerFlow.Application.Options;
using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using Microsoft.Extensions.Options;

namespace LayerFlow.Application.Services;

public class CalculadoraOrcamento
{
    private readonly PrecificacaoOptions _options;

    public CalculadoraOrcamento(IOptions<PrecificacaoOptions> options)
    {
        _options = options.Value;
    }

    public Orcamento Calcular(Pedido pedido, decimal valorFrete, DateTime? dataReferencia = null)
    {
        ArgumentNullException.ThrowIfNull(pedido);

        if (pedido.Itens is null || pedido.Itens.Count == 0)
            throw new InvalidOperationException("O pedido deve possuir ao menos um item para gerar orçamento.");

        if (valorFrete < 0)
            throw new InvalidOperationException("O valor do frete não pode ser negativo.");

        decimal somaCustoMaterial = 0m;
        decimal somaCustoEnergia = 0m;
        decimal somaCustoMaquina = 0m;
        decimal somaCustoMaoDeObra = 0m;
        decimal custoTotal = 0m;
        decimal valorPecas = 0m;

        foreach (var item in pedido.Itens)
        {
            if (item.Material is null)
                throw new InvalidOperationException($"O material do item '{item.NomePeca}' não foi carregado.");

            if (!item.Material.Ativo)
                throw new InvalidOperationException($"O material '{item.Material.Nome}' está inativo.");

            if (item.Quantidade < 1)
                throw new InvalidOperationException($"A quantidade do item '{item.NomePeca}' deve ser maior ou igual a 1.");

            if (item.PesoGramas <= 0)
                throw new InvalidOperationException($"O peso em gramas do item '{item.NomePeca}' deve ser maior que zero.");

            if (item.TempoMinutos <= 0)
                throw new InvalidOperationException($"O tempo de impressão do item '{item.NomePeca}' deve ser maior que zero.");

            var custoMaterialUn = (item.PesoGramas / 1000m) * item.Material.CustoPorKg;
            var custoEnergiaUn = (item.TempoMinutos / 60m) * (_options.PotenciaMediaWatts / 1000m) * _options.PrecoKwh;
            var custoMaquinaUn = (item.TempoMinutos / 60m) * _options.CustoHoraMaquina;
            var custoMaoDeObraUn = (item.AcabamentoMinutos / 60m) * _options.ValorHoraMaoDeObra;

            var custoBase = custoMaterialUn + custoEnergiaUn + custoMaquinaUn + custoMaoDeObraUn;

            item.CustoUnitario = Arredondar(custoBase * (1m + _options.TaxaFalha));
            item.PrecoUnitario = Arredondar(item.CustoUnitario * (1m + _options.MargemLucro));

            var subtotalItem = item.PrecoUnitario * item.Quantidade;

            somaCustoMaterial += custoMaterialUn * item.Quantidade;
            somaCustoEnergia += custoEnergiaUn * item.Quantidade;
            somaCustoMaquina += custoMaquinaUn * item.Quantidade;
            somaCustoMaoDeObra += custoMaoDeObraUn * item.Quantidade;

            custoTotal += item.CustoUnitario * item.Quantidade;
            valorPecas += subtotalItem;
        }

        var dataGeracao = dataReferencia ?? DateTime.UtcNow;

        return new Orcamento
        {
            PedidoId = pedido.Id,
            Pedido = pedido,
            CustoMaterial = Arredondar(somaCustoMaterial),
            CustoEnergia = Arredondar(somaCustoEnergia),
            CustoMaquina = Arredondar(somaCustoMaquina),
            CustoMaoDeObra = Arredondar(somaCustoMaoDeObra),
            CustoTotal = Arredondar(custoTotal),
            ValorPecas = Arredondar(valorPecas),
            ValorFrete = Arredondar(valorFrete),
            ValorTotal = Arredondar(valorPecas + valorFrete),
            Status = StatusOrcamento.Pendente,
            DataGeracao = dataGeracao,
            DataValidade = dataGeracao.AddDays(_options.ValidadeOrcamentoDias)
        };
    }

    private static decimal Arredondar(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}
