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
    }
}
