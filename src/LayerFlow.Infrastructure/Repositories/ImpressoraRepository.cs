using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using LayerFlow.Domain.Interfaces;
using LayerFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LayerFlow.Infrastructure.Repositories;

public class ImpressoraRepository : IImpressoraRepository
{
    private readonly AppDbContext _context;

    public ImpressoraRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Impressora>> ListarAsync(
        Tecnologia? tecnologia,
        StatusImpressora? status,
        bool? ativa,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Impressoras.AsNoTracking().AsQueryable();

        if (tecnologia.HasValue)
            query = query.Where(i => i.Tecnologia == tecnologia.Value);

        if (status.HasValue)
            query = query.Where(i => i.Status == status.Value);

        if (ativa.HasValue)
            query = query.Where(i => i.Ativa == ativa.Value);

        return await query
            .OrderBy(i => i.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<Impressora?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Impressoras
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<bool> PossuiOrdensProducaoAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.OrdensProducao
            .AnyAsync(o => o.ImpressoraId == id, cancellationToken);
    }

    public async Task AdicionarAsync(Impressora impressora, CancellationToken cancellationToken = default)
    {
        await _context.Impressoras.AddAsync(impressora, cancellationToken);
    }

    public void Atualizar(Impressora impressora)
    {
        _context.Impressoras.Update(impressora);
    }

    public void Remover(Impressora impressora)
    {
        _context.Impressoras.Remove(impressora);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
