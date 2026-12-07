using Microsoft.Extensions.DependencyInjection;
using OficinaMecanica.Domain.Interfaces;
using OficinaMecanica.Infrastructure.Repositories;
using OficinaMecanica.Infrastructure.Utils;

namespace OficinaMecanica.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IVeiculoRepository, VeiculoRepository>();
        services.AddScoped<IOrdemServicoRepository, OrdemServicoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
