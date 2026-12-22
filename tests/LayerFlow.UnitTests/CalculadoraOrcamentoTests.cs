using LayerFlow.Application.Options;
using LayerFlow.Application.Services;
using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using Microsoft.Extensions.Options;

namespace LayerFlow.UnitTests;

public class CalculadoraOrcamentoTests
{
    [Fact]
    public void Calcular_ExemploResolvido_DeveCalcularCustosValoresEValidadeCorretamente()
    {
        // Arrange
        var options = Options.Create(new PrecificacaoOptions
        {
            PrecoKwh = 0.95m,
            PotenciaMediaWatts = 150m,
            CustoHoraMaquina = 2.50m,
            ValorHoraMaoDeObra = 30.00m,
            TaxaFalha = 0.10m,
            MargemLucro = 0.60m,
            ValidadeOrcamentoDias = 7,
            UfOrigem = "SC"
        });

        var calculadora = new CalculadoraOrcamento(options);

        var plaPreto = new Material
        {
            Id = 1,
            Sku = "PLA-PRETO-175",
            Nome = "PLA Preto",
            Tipo = TipoMaterial.PLA,
            CustoPorKg = 120.00m,
            Ativo = true
        };

        var petgBranco = new Material
        {
            Id = 2,
            Sku = "PETG-BRANCO-175",
            Nome = "PETG Branco",
            Tipo = TipoMaterial.PETG,
            CustoPorKg = 140.00m,
            Ativo = true
        };

        var item1 = new ItemPedido
        {
            NomePeca = "Suporte de headset",
            Material = plaPreto,
            MaterialId = plaPreto.Id,
            Quantidade = 2,
            PesoGramas = 85m,
            TempoMinutos = 270,
            AcabamentoMinutos = 15
        };

        var item2 = new ItemPedido
        {
            NomePeca = "Engrenagem",
            Material = petgBranco,
            MaterialId = petgBranco.Id,
            Quantidade = 4,
            PesoGramas = 30m,
            TempoMinutos = 90,
            AcabamentoMinutos = 0
        };

        var pedido = new Pedido
        {
            Codigo = "LF-2026-000001",
            TipoEntrega = TipoEntrega.Transportadora,
            Itens = new List<ItemPedido> { item1, item2 }
        };

        var dataReferencia = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
        var valorFrete = 18.00m;

        // Act
        var orcamento = calculadora.Calcular(pedido, valorFrete, dataReferencia);

        // Assert
        Assert.Equal(32.55m, item1.CustoUnitario);
        Assert.Equal(52.08m, item1.PrecoUnitario);
        Assert.Equal(8.98m, item2.CustoUnitario);
        Assert.Equal(14.37m, item2.PrecoUnitario);

        Assert.Equal(37.20m, orcamento.CustoMaterial);
        Assert.Equal(2.14m, orcamento.CustoEnergia);
        Assert.Equal(37.50m, orcamento.CustoMaquina);
        Assert.Equal(15.00m, orcamento.CustoMaoDeObra);

        Assert.Equal(101.02m, orcamento.CustoTotal);
        Assert.Equal(161.64m, orcamento.ValorPecas);
        Assert.Equal(18.00m, orcamento.ValorFrete);
        Assert.Equal(179.64m, orcamento.ValorTotal);

        Assert.Equal(StatusOrcamento.Pendente, orcamento.Status);
        Assert.Equal(dataReferencia, orcamento.DataGeracao);
        Assert.Equal(dataReferencia.AddDays(7), orcamento.DataValidade);
    }
}
