using Microsoft.Extensions.DependencyInjection;
using FilaVirtual.Application.Interfaces;
using FilaVirtual.Application.Services;

namespace FilaVirtual.Application;

/// <summary>
/// Configuração centralizada da injeção de dependências da camada Application.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da camada Application no container de injeção de dependências.
    /// </summary>
    /// <param name="services">Coleção de serviços do aplicativo.</param>
    /// <returns>A mesma instância de <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IWaitTimeEstimator, WaitTimeEstimator>();

        return services;
    }
}
