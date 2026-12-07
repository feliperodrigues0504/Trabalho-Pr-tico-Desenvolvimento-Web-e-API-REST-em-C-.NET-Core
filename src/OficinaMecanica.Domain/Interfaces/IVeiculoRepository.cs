using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Domain.Interfaces;

public interface IVeiculoRepository : IRepository<Veiculo>
{
    Task<IEnumerable<Veiculo>> ObterTodosComOrdensServicoAsync();
    Task<Veiculo?> ObterPorIdComOrdensServicoAsync(Guid id);
    Task<bool> PossuiOrdensServicoAsync(Guid veiculoId);
    Task<bool> ExistePlacaAsync(string placa, Guid? ignorarVeiculoId = null);
}
