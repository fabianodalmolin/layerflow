using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;

namespace LayerFlow.UnitTests;

public class MaterialTests
{
    [Fact]
    public void RegistrarMovimentacao_EntradaESaida_DeveAtualizarSaldoEGerarExtrato()
    {
        // Arrange
        var material = new Material
        {
            Id = 1,
            Sku = "PLA-PRETO-175",
            Nome = "PLA Preto",
            Tipo = TipoMaterial.PLA,
            EstoqueMinimoGramas = 200m
        };

        // Act
        var entrada = material.RegistrarMovimentacao(TipoMovimentacao.Entrada, 1000m, "Compra NF-001", "NF-001");
        var saida = material.RegistrarMovimentacao(TipoMovimentacao.Saida, 175m, "Conclusão OP #10", "OP-10");

        // Assert
        Assert.Equal(825m, material.EstoqueGramas);
        Assert.Equal(1000m, entrada.SaldoApos);
        Assert.Equal(825m, saida.SaldoApos);
        Assert.Equal(2, material.Movimentacoes.Count);
        Assert.False(material.EstaComEstoqueBaixo());
    }

    [Fact]
    public void RegistrarMovimentacao_SaidaMaiorQueSaldo_DeveLancarExcecaoEManterSaldo()
    {
        // Arrange
        var material = new Material { Id = 1, Sku = "PLA-PRETO-175", Nome = "PLA Preto" };
        material.RegistrarMovimentacao(TipoMovimentacao.Entrada, 100m, "Saldo inicial");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            material.RegistrarMovimentacao(TipoMovimentacao.Saida, 150m, "Impressão", "OP-1"));

        Assert.Equal(100m, material.EstoqueGramas);
        Assert.Single(material.Movimentacoes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void RegistrarMovimentacao_QuantidadeMenorOuIgualAZero_DeveLancarExcecao(decimal quantidade)
    {
        // Arrange
        var material = new Material { Id = 1, Sku = "PLA-PRETO-175", Nome = "PLA Preto" };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            material.RegistrarMovimentacao(TipoMovimentacao.Entrada, quantidade, "Teste"));
    }

    [Fact]
    public void RegistrarAjusteNegativo_ComMotivoValido_DeveReduzirSaldoERegistrarMovimentacaoNegativa()
    {
        // Arrange
        var material = new Material { Id = 1, Sku = "PETG-01", Nome = "PETG Branco" };
        material.RegistrarMovimentacao(TipoMovimentacao.Entrada, 500m, "Compra");

        // Act
        var ajuste = material.RegistrarAjusteNegativo(120m, "Perda por umidade");

        // Assert
        Assert.Equal(380m, material.EstoqueGramas);
        Assert.Equal(TipoMovimentacao.Ajuste, ajuste.Tipo);
        Assert.Equal(-120m, ajuste.QuantidadeGramas);
        Assert.Equal(380m, ajuste.SaldoApos);
    }

    [Fact]
    public void RegistrarAjusteNegativo_SemMotivo_DeveLancarExcecao()
    {
        // Arrange
        var material = new Material { Id = 1, Sku = "PETG-01", Nome = "PETG Branco" };
        material.RegistrarMovimentacao(TipoMovimentacao.Entrada, 500m, "Compra");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            material.RegistrarAjusteNegativo(50m, " "));
    }

    [Theory]
    [InlineData(200, 200, true)]
    [InlineData(150, 200, true)]
    [InlineData(201, 200, false)]
    public void EstaComEstoqueBaixo_DeveRespeitarEstoqueMinimo(decimal saldoInicial, decimal minimo, bool esperado)
    {
        // Arrange
        var material = new Material
        {
            Id = 1,
            Sku = "ABS-01",
            Nome = "ABS Cinza",
            EstoqueMinimoGramas = minimo
        };

        if (saldoInicial > 0)
            material.RegistrarMovimentacao(TipoMovimentacao.Entrada, saldoInicial, "Entrada");

        // Act
        var estoqueBaixo = material.EstaComEstoqueBaixo();

        // Assert
        Assert.Equal(esperado, estoqueBaixo);
    }
}
