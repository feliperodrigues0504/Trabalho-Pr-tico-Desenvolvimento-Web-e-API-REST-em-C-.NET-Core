using Microsoft.EntityFrameworkCore;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Interfaces;
using OficinaMecanica.Infrastructure.Data;

namespace OficinaMecanica.Infrastructure.Repositories;

public class OrdemServicoRepository : RepositoryBase<OrdemServico>, IOrdemServicoRepository
{
    public OrdemServicoRepository(AppDbContext context) : base(context) { }

    // .Include() traz o Veículo (entidade pai) junto com cada OS
    public async Task<IEnumerable<OrdemServico>> ObterTodasComVeiculoAsync()
    {
        return await _context.OrdensServico
            .AsNoTracking()
            .Include(o => o.Veiculo)
            .OrderByDescending(o => o.DataEntrada)
            .ToListAsync();
    }

    public async Task<OrdemServico?> ObterPorIdComVeiculoAsync(Guid id)
    {
        return await _context.OrdensServico
            .AsNoTracking()
            .Include(o => o.Veiculo)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
}
