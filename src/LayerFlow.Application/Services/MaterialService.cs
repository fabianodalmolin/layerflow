using LayerFlow.Application.DTOs;
using LayerFlow.Application.Interfaces;
using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using LayerFlow.Domain.Interfaces;

namespace LayerFlow.Application.Services;

public class MaterialService : IMaterialService
{
    private readonly IMaterialRepository _repository;

    public MaterialService(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<MaterialResponse>> ListarAsync(
        TipoMaterial? tipo,
        bool? ativo,
        CancellationToken cancellationToken = default)
    {
        var materiais = await _repository.ListarAsync(tipo, ativo, cancellationToken);
        return materiais.Select(MapearParaResponse);
    }

    public async Task<MaterialResponse> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var material = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Material com Id {id} não encontrado.");

        return MapearParaResponse(material);
    }

    public async Task<MaterialResponse> CriarAsync(
        CriarMaterialRequest request,
        CancellationToken cancellationToken = default)
    {
        var existente = await _repository.ObterPorSkuAsync(request.Sku.Trim(), cancellationToken);
        if (existente is not null)
            throw new InvalidOperationException($"Já existe um material cadastrado com o SKU '{request.Sku}'.");

        var material = new Material
        {
            Sku = request.Sku.Trim(),
            Nome = request.Nome.Trim(),
            Tipo = request.Tipo,
            Cor = request.Cor.Trim(),
            Marca = request.Marca.Trim(),
            CustoPorKg = request.CustoPorKg,
            EstoqueMinimoGramas = request.EstoqueMinimoGramas,
            Ativo = true
        };

        await _repository.AdicionarAsync(material, cancellationToken);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(material);
    }

    public async Task<MaterialResponse> AtualizarAsync(
        int id,
        AtualizarMaterialRequest request,
        CancellationToken cancellationToken = default)
    {
        var material = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Material com Id {id} não encontrado.");

        var skuNormalizado = request.Sku.Trim();
        var existenteComSku = await _repository.ObterPorSkuAsync(skuNormalizado, cancellationToken);
        if (existenteComSku is not null && existenteComSku.Id != id)
            throw new InvalidOperationException($"Já existe outro material cadastrado com o SKU '{request.Sku}'.");

        material.Sku = skuNormalizado;
        material.Nome = request.Nome.Trim();
        material.Tipo = request.Tipo;
        material.Cor = request.Cor.Trim();
        material.Marca = request.Marca.Trim();
        material.CustoPorKg = request.CustoPorKg;
        material.EstoqueMinimoGramas = request.EstoqueMinimoGramas;
        material.Ativo = request.Ativo;

        _repository.Atualizar(material);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearParaResponse(material);
    }

    public async Task RemoverAsync(int id, CancellationToken cancellationToken = default)
    {
        var material = await _repository.ObterPorIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Material com Id {id} não encontrado.");

        var possuiVinculos = await _repository.PossuiVinculosAsync(id, cancellationToken);
        if (possuiVinculos)
        {
            material.Ativo = false;
            _repository.Atualizar(material);
        }
        else
        {
            _repository.Remover(material);
        }

        await _repository.SalvarAlteracoesAsync(cancellationToken);
    }

    public async Task<IEnumerable<MaterialEstoqueBaixoResponse>> ListarEstoqueBaixoAsync(
        CancellationToken cancellationToken = default)
    {
        var materiais = await _repository.ListarEstoqueBaixoAsync(cancellationToken);

        return materiais.Select(m => new MaterialEstoqueBaixoResponse(
            m.Id,
            m.Sku,
            m.Nome,
            m.Tipo,
            m.Cor,
            m.EstoqueGramas,
            m.EstoqueMinimoGramas,
            Math.Max(0, m.EstoqueMinimoGramas - m.EstoqueGramas)
        ));
    }

    public async Task<IEnumerable<MovimentacaoEstoqueResponse>> ListarMovimentacoesAsync(
        int materialId,
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken cancellationToken = default)
    {
        _ = await _repository.ObterPorIdAsync(materialId, cancellationToken)
            ?? throw new KeyNotFoundException($"Material com Id {materialId} não encontrado.");

        var movimentacoes = await _repository.ListarMovimentacoesAsync(
            materialId, dataInicio, dataFim, cancellationToken);

        return movimentacoes.Select(MapearMovimentacaoParaResponse);
    }

    public async Task<MovimentacaoEstoqueResponse> MovimentarEstoqueAsync(
        int materialId,
        MovimentarEstoqueRequest request,
        CancellationToken cancellationToken = default)
    {
        var material = await _repository.ObterPorIdAsync(materialId, cancellationToken)
            ?? throw new KeyNotFoundException($"Material com Id {materialId} não encontrado.");

        MovimentacaoEstoque movimentacao;

        switch (request.Tipo)
        {
            case TipoMovimentacao.Entrada:
                if (request.QuantidadeGramas <= 0)
                    throw new ArgumentException("A quantidade em gramas para entrada deve ser maior que zero.");

                movimentacao = material.RegistrarMovimentacao(
                    TipoMovimentacao.Entrada,
                    request.QuantidadeGramas,
                    request.Motivo,
                    request.DocumentoReferencia);
                break;

            case TipoMovimentacao.Ajuste:
                if (request.QuantidadeGramas == 0)
                    throw new ArgumentException("A quantidade em gramas para ajuste não pode ser zero.");

                if (string.IsNullOrWhiteSpace(request.Motivo))
                    throw new ArgumentException("O motivo é obrigatório para ajustes de estoque.");

                if (request.QuantidadeGramas > 0)
                {
                    movimentacao = material.RegistrarMovimentacao(
                        TipoMovimentacao.Ajuste,
                        request.QuantidadeGramas,
                        request.Motivo,
                        request.DocumentoReferencia);
                }
                else
                {
                    movimentacao = material.RegistrarAjusteNegativo(
                        Math.Abs(request.QuantidadeGramas),
                        request.Motivo);
                    movimentacao.DocumentoReferencia = request.DocumentoReferencia;
                }
                break;

            default:
                throw new ArgumentException("Movimentações manuais permitem apenas os tipos Entrada ou Ajuste.");
        }

        await _repository.AdicionarMovimentacaoAsync(movimentacao, cancellationToken);
        _repository.Atualizar(material);
        await _repository.SalvarAlteracoesAsync(cancellationToken);

        return MapearMovimentacaoParaResponse(movimentacao);
    }

    private static MaterialResponse MapearParaResponse(Material material) => new(
        material.Id,
        material.Sku,
        material.Nome,
        material.Tipo,
        material.Cor,
        material.Marca,
        material.CustoPorKg,
        material.EstoqueGramas,
        material.EstoqueMinimoGramas,
        material.Ativo,
        material.EstaComEstoqueBaixo()
    );

    private static MovimentacaoEstoqueResponse MapearMovimentacaoParaResponse(MovimentacaoEstoque mov) => new(
        mov.Id,
        mov.MaterialId,
        mov.Tipo,
        mov.QuantidadeGramas,
        mov.SaldoApos,
        mov.Motivo,
        mov.DocumentoReferencia,
        mov.Data
    );
}
