using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;

namespace LayerFlow.UnitTests;

public class ImpressoraTests
{
    [Theory]
    [InlineData(Tecnologia.FDM, TipoMaterial.PLA, true)]
    [InlineData(Tecnologia.FDM, TipoMaterial.PETG, true)]
    [InlineData(Tecnologia.FDM, TipoMaterial.ABS, true)]
    [InlineData(Tecnologia.FDM, TipoMaterial.TPU, true)]
    [InlineData(Tecnologia.FDM, TipoMaterial.Resina, false)]
    [InlineData(Tecnologia.SLA, TipoMaterial.Resina, true)]
    [InlineData(Tecnologia.SLA, TipoMaterial.PLA, false)]
    public void EhCompativelCom_DeveValidarTecnologiaVsTipoMaterial(
        Tecnologia tecnologia,
        TipoMaterial tipoMaterial,
        bool esperado)
    {
        // Arrange
        var impressora = new Impressora
        {
            Id = 1,
            Nome = "Impressora Teste",
            Modelo = "Modelo X",
            Tecnologia = tecnologia
        };

        // Act
        var compativel = impressora.EhCompativelCom(tipoMaterial);

        // Assert
        Assert.Equal(esperado, compativel);
    }

    [Fact]
    public void AlterarStatusManual_ParaManutencaoQuandoDisponivel_DeveAlterarStatus()
    {
        // Arrange
        var impressora = new Impressora
        {
            Id = 1,
            Nome = "Bambu Lab A1",
            Tecnologia = Tecnologia.FDM,
            Status = StatusImpressora.Disponivel
        };

        // Act
        impressora.AlterarStatusManual(StatusImpressora.Manutencao);

        // Assert
        Assert.Equal(StatusImpressora.Manutencao, impressora.Status);
    }

    [Fact]
    public void AlterarStatusManual_ParaManutencaoQuandoImprimindo_DeveLancarExcecao()
    {
        // Arrange
        var impressora = new Impressora
        {
            Id = 1,
            Nome = "Bambu Lab A1",
            Tecnologia = Tecnologia.FDM,
            Status = StatusImpressora.Imprimindo
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            impressora.AlterarStatusManual(StatusImpressora.Manutencao));
    }

    [Fact]
    public void AlterarStatusManual_ParaImprimindo_DeveLancarExcecao()
    {
        // Arrange
        var impressora = new Impressora
        {
            Id = 1,
            Nome = "Bambu Lab A1",
            Tecnologia = Tecnologia.FDM,
            Status = StatusImpressora.Disponivel
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            impressora.AlterarStatusManual(StatusImpressora.Imprimindo));
    }
}
