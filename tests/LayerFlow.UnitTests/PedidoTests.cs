using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;

namespace LayerFlow.UnitTests;

public class PedidoTests
{
    [Theory]
    [InlineData(StatusPedido.Recebido, StatusPedido.Orcado)]
    [InlineData(StatusPedido.Recebido, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.Orcado, StatusPedido.Orcado)]
    [InlineData(StatusPedido.Orcado, StatusPedido.Aprovado)]
    [InlineData(StatusPedido.Orcado, StatusPedido.Recusado)]
    [InlineData(StatusPedido.Orcado, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.Aprovado, StatusPedido.EmProducao)]
    [InlineData(StatusPedido.Aprovado, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.EmProducao, StatusPedido.Pronto)]
    [InlineData(StatusPedido.Pronto, StatusPedido.Enviado)]
    [InlineData(StatusPedido.Enviado, StatusPedido.Entregue)]
    public void PodeTransicionarPara_TransicaoValida_DeveRetornarTrue(StatusPedido origem, StatusPedido destino)
    {
        // Arrange
        var pedido = CriarPedidoNoStatus(origem);

        // Act
        var pode = pedido.PodeTransicionarPara(destino);

        // Assert
        Assert.True(pode);
    }

    [Theory]
    [InlineData(StatusPedido.Recebido, StatusPedido.Aprovado)]
    [InlineData(StatusPedido.Recebido, StatusPedido.EmProducao)]
    [InlineData(StatusPedido.Orcado, StatusPedido.Pronto)]
    [InlineData(StatusPedido.EmProducao, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.Pronto, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.Enviado, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.Entregue, StatusPedido.Cancelado)]
    [InlineData(StatusPedido.Recusado, StatusPedido.Orcado)]
    [InlineData(StatusPedido.Cancelado, StatusPedido.Recebido)]
    public void AlterarStatus_TransicaoInvalida_DeveLancarExcecao(StatusPedido origem, StatusPedido destino)
    {
        // Arrange
        var pedido = CriarPedidoNoStatus(origem);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            pedido.AlterarStatus(destino, "operador@layerflow.com", "Tentativa inválida"));
    }

    [Fact]
    public void AlterarStatus_FluxoCompleto_DeveAtualizarStatusERegistrarHistorico()
    {
        // Arrange
        var pedido = new Pedido { Id = 1, Codigo = "LF-2026-000001" };
        pedido.RegistrarCriacaoNoHistorico("admin@layerflow.com");

        // Act
        pedido.AlterarStatus(StatusPedido.Orcado, "admin@layerflow.com", "Orçamento gerado");
        pedido.AlterarStatus(StatusPedido.Aprovado, "cliente", "Aprovado pelo cliente");
        pedido.AlterarStatus(StatusPedido.EmProducao, "operador@layerflow.com", "Impressão iniciada");
        pedido.AlterarStatus(StatusPedido.Pronto, "operador@layerflow.com", "Peças concluídas");
        pedido.AlterarStatus(StatusPedido.Enviado, "operador@layerflow.com", "Código BR123456");
        pedido.AlterarStatus(StatusPedido.Entregue, "operador@layerflow.com", "Recebido por João");

        // Assert
        Assert.Equal(StatusPedido.Entregue, pedido.Status);
        Assert.Equal(7, pedido.Historicos.Count);

        var ultimoRegistro = pedido.Historicos.Last();
        Assert.Equal(StatusPedido.Enviado, ultimoRegistro.StatusAnterior);
        Assert.Equal(StatusPedido.Entregue, ultimoRegistro.StatusNovo);
        Assert.Equal("Recebido por João", ultimoRegistro.Observacao);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AlterarStatus_ParaCanceladoSemMotivo_DeveLancarExcecao(string? motivo)
    {
        // Arrange
        var pedido = new Pedido { Id = 1, Codigo = "LF-2026-000001" };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            pedido.AlterarStatus(StatusPedido.Cancelado, "admin@layerflow.com", motivo));
    }

    [Fact]
    public void AlterarStatus_ParaCanceladoComMotivo_DeveDefinirMotivoCancelamento()
    {
        // Arrange
        var pedido = new Pedido { Id = 1, Codigo = "LF-2026-000001" };

        // Act
        pedido.AlterarStatus(StatusPedido.Cancelado, "admin@layerflow.com", "Cliente desistiu");

        // Assert
        Assert.Equal(StatusPedido.Cancelado, pedido.Status);
        Assert.Equal("Cliente desistiu", pedido.MotivoCancelamento);
    }

    private static Pedido CriarPedidoNoStatus(StatusPedido statusDesejado)
    {
        var pedido = new Pedido { Id = 1, Codigo = "LF-2026-000001" };

        switch (statusDesejado)
        {
            case StatusPedido.Recebido:
                return pedido;
            case StatusPedido.Orcado:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                return pedido;
            case StatusPedido.Aprovado:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                pedido.AlterarStatus(StatusPedido.Aprovado, "sistema");
                return pedido;
            case StatusPedido.EmProducao:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                pedido.AlterarStatus(StatusPedido.Aprovado, "sistema");
                pedido.AlterarStatus(StatusPedido.EmProducao, "sistema");
                return pedido;
            case StatusPedido.Pronto:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                pedido.AlterarStatus(StatusPedido.Aprovado, "sistema");
                pedido.AlterarStatus(StatusPedido.EmProducao, "sistema");
                pedido.AlterarStatus(StatusPedido.Pronto, "sistema");
                return pedido;
            case StatusPedido.Enviado:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                pedido.AlterarStatus(StatusPedido.Aprovado, "sistema");
                pedido.AlterarStatus(StatusPedido.EmProducao, "sistema");
                pedido.AlterarStatus(StatusPedido.Pronto, "sistema");
                pedido.AlterarStatus(StatusPedido.Enviado, "sistema");
                return pedido;
            case StatusPedido.Entregue:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                pedido.AlterarStatus(StatusPedido.Aprovado, "sistema");
                pedido.AlterarStatus(StatusPedido.EmProducao, "sistema");
                pedido.AlterarStatus(StatusPedido.Pronto, "sistema");
                pedido.AlterarStatus(StatusPedido.Enviado, "sistema");
                pedido.AlterarStatus(StatusPedido.Entregue, "sistema");
                return pedido;
            case StatusPedido.Recusado:
                pedido.AlterarStatus(StatusPedido.Orcado, "sistema");
                pedido.AlterarStatus(StatusPedido.Recusado, "sistema", "Prazo longo");
                return pedido;
            case StatusPedido.Cancelado:
                pedido.AlterarStatus(StatusPedido.Cancelado, "sistema", "Cancelado");
                return pedido;
            default:
                throw new ArgumentOutOfRangeException(nameof(statusDesejado));
        }
    }
}
