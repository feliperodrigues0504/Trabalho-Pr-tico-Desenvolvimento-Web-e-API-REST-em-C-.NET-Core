using Microsoft.EntityFrameworkCore;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Interfaces;
using OficinaMecanica.Infrastructure.Data;

namespace OficinaMecanica.Infrastructure.Repositories;

public class VeiculoRepository : RepositoryBase<Veiculo>, IVeiculoRepository
{
    public VeiculoRepository(AppDbContext context) : base(context) { }

    public override async Task<IEnumerable<Veiculo>> ObterTodosAsync()
    {
        return await _context.Veiculos
            .AsNoTracking()
            .OrderBy(v => v.Modelo)
            .ToListAsync();
    }

    public async Task<IEnumerable<Veiculo>> ObterTodosComOrdensServicoAsync()
    {
        return await _context.Veiculos
            .AsNoTracking()
            .Include(v => v.OrdensServico)
            .OrderBy(v => v.Modelo)
            .ToListAsync();
    }

    public async Task<Veiculo?> ObterPorIdComOrdensServicoAsync(Guid id)
    {
        return await _context.Veiculos
            .AsNoTracking()
            .Include(v => v.OrdensServico)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> PossuiOrdensServicoAsync(Guid veiculoId)
    {
        return await _context.OrdensServico
            .AnyAsync(o => o.VeiculoId == veiculoId);
    }

    public async Task<bool> ExistePlacaAsync(string placa, Guid? ignorarVeiculoId = null)
    {
        return await _context.Veiculos
            .AnyAsync(v => v.Placa == placa
                && (ignorarVeiculoId == null || v.Id != ignorarVeiculoId));
    }
}
