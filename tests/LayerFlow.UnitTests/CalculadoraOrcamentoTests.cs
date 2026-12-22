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

    [Theory]
    [InlineData(0.05, 0.01)]
    [InlineData(0.25, 0.03)]
    [InlineData(1.245, 0.12)]
    [InlineData(1.255, 0.13)]
    public void Calcular_ArredondamentoAwayFromZero_DeveArredondarCorretamente(double pesoGramas, double custoEsperado)
    {
        // Arrange
        var options = Options.Create(new PrecificacaoOptions
        {
            PrecoKwh = 0m,
            PotenciaMediaWatts = 0m,
            CustoHoraMaquina = 0m,
            ValorHoraMaoDeObra = 0m,
            TaxaFalha = 0m,
            MargemLucro = 0m,
            ValidadeOrcamentoDias = 7,
            UfOrigem = "SC"
        });

        var calculadora = new CalculadoraOrcamento(options);

        var material = new Material
        {
            Id = 1,
            Sku = "PLA-TESTE",
            Nome = "PLA Teste",
            Tipo = TipoMaterial.PLA,
            CustoPorKg = 100.00m,
            Ativo = true
        };

        var item = new ItemPedido
        {
            NomePeca = "Peca Teste",
            Material = material,
            MaterialId = material.Id,
            Quantidade = 1,
            PesoGramas = (decimal)pesoGramas,
            TempoMinutos = 10,
            AcabamentoMinutos = 0
        };

        var pedido = new Pedido
        {
            Codigo = "LF-2026-000002",
            Itens = new List<ItemPedido> { item }
        };

        // Act
        var orcamento = calculadora.Calcular(pedido, 0m);

        // Assert
        Assert.Equal((decimal)custoEsperado, item.CustoUnitario);
        Assert.Equal((decimal)custoEsperado, orcamento.CustoTotal);
    }

    [Fact]
    public void Calcular_PedidoSemItens_DeveLancarExcecao()
    {
        // Arrange
        var options = Options.Create(new PrecificacaoOptions());
        var calculadora = new CalculadoraOrcamento(options);
        var pedido = new Pedido { Codigo = "LF-2026-000003" };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => calculadora.Calcular(pedido, 0m));
    }

    [Fact]
    public void Calcular_MaterialInativo_DeveLancarExcecao()
    {
        // Arrange
        var options = Options.Create(new PrecificacaoOptions());
        var calculadora = new CalculadoraOrcamento(options);

        var materialInativo = new Material
        {
            Id = 3,
            Sku = "ABS-INATIVO",
            Nome = "ABS Inativo",
            Tipo = TipoMaterial.ABS,
            CustoPorKg = 100m,
            Ativo = false
        };

        var pedido = new Pedido
        {
            Codigo = "LF-2026-000004",
            Itens = new List<ItemPedido>
            {
                new ItemPedido
                {
                    NomePeca = "Suporte",
                    Material = materialInativo,
                    MaterialId = materialInativo.Id,
                    Quantidade = 1,
                    PesoGramas = 20m,
                    TempoMinutos = 30
                }
            }
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => calculadora.Calcular(pedido, 0m));
    }

    [Fact]
    public void Calcular_FreteNegativo_DeveLancarExcecao()
    {
        // Arrange
        var options = Options.Create(new PrecificacaoOptions());
        var calculadora = new CalculadoraOrcamento(options);

        var material = new Material
        {
            Id = 1,
            Sku = "PLA-PRETO",
            Nome = "PLA Preto",
            Tipo = TipoMaterial.PLA,
            CustoPorKg = 120m,
            Ativo = true
        };

        var pedido = new Pedido
        {
            Codigo = "LF-2026-000005",
            Itens = new List<ItemPedido>
            {
                new ItemPedido
                {
                    NomePeca = "Suporte",
                    Material = material,
                    MaterialId = material.Id,
                    Quantidade = 1,
                    PesoGramas = 20m,
                    TempoMinutos = 30
                }
            }
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => calculadora.Calcular(pedido, -10m));
    }
}
