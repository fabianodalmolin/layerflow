using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using LayerFlow.Domain.Interfaces;
using LayerFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LayerFlow.Infrastructure.Repositories;

public class MaterialRepository : IMaterialRepository
{
    private readonly AppDbContext _context;

    public MaterialRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Material>> ListarAsync(
        TipoMaterial? tipo,
        bool? ativo,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Materiais.AsNoTracking().AsQueryable();

        if (tipo.HasValue)
            query = query.Where(m => m.Tipo == tipo.Value);

        if (ativo.HasValue)
            query = query.Where(m => m.Ativo == ativo.Value);

        return await query
            .OrderBy(m => m.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<Material?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Materiais
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<Material?> ObterPorSkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        return await _context.Materiais
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Sku == sku, cancellationToken);
    }

    public async Task<IEnumerable<Material>> ListarEstoqueBaixoAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Materiais
            .AsNoTracking()
            .Where(m => m.Ativo && m.EstoqueGramas <= m.EstoqueMinimoGramas)
            .OrderBy(m => m.EstoqueGramas)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> PossuiVinculosAsync(int id, CancellationToken cancellationToken = default)
    {
        var possuiMovimentacoes = await _context.MovimentacoesEstoque
            .AnyAsync(m => m.MaterialId == id, cancellationToken);

        if (possuiMovimentacoes)
            return true;

        return await _context.ItensPedido
            .AnyAsync(i => i.MaterialId == id, cancellationToken);
    }

    public async Task<IEnumerable<MovimentacaoEstoque>> ListarMovimentacoesAsync(
        int materialId,
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken cancellationToken = default)
    {
        var query = _context.MovimentacoesEstoque
            .AsNoTracking()
            .Where(m => m.MaterialId == materialId);

        if (dataInicio.HasValue)
            query = query.Where(m => m.Data >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(m => m.Data <= dataFim.Value);

        return await query
            .OrderByDescending(m => m.Data)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(Material material, CancellationToken cancellationToken = default)
    {
        await _context.Materiais.AddAsync(material, cancellationToken);
    }

    public async Task AdicionarMovimentacaoAsync(
        MovimentacaoEstoque movimentacao,
        CancellationToken cancellationToken = default)
    {
        await _context.MovimentacoesEstoque.AddAsync(movimentacao, cancellationToken);
    }

    public void Atualizar(Material material)
    {
        _context.Materiais.Update(material);
    }

    public void Remover(Material material)
    {
        _context.Materiais.Remove(material);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
