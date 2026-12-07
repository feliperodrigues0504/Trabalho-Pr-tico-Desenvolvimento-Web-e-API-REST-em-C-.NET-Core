namespace OficinaMecanica.Domain.Interfaces;

public interface IUnitOfWork
{
    Task<int> CommitAsync();
}
