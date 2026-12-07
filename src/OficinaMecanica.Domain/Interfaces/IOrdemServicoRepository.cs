using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Domain.Interfaces;

public interface IOrdemServicoRepository : IRepository<OrdemServico>
{
    Task<IEnumerable<OrdemServico>> ObterTodasComVeiculoAsync();
    Task<OrdemServico?> ObterPorIdComVeiculoAsync(Guid id);
}
