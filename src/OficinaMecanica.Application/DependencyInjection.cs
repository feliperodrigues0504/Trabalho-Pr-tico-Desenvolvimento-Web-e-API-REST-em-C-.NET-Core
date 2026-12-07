using Microsoft.Extensions.DependencyInjection;
using OficinaMecanica.Application.Services;

namespace OficinaMecanica.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<VeiculoAppService>();
        services.AddScoped<OrdemServicoAppService>();

        return services;
    }
}
