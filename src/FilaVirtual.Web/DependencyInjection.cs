using Microsoft.Extensions.DependencyInjection;
using FilaVirtual.Application.Interfaces;
using FilaVirtual.Application.Services;
using FilaVirtual.Infrastructure.Data;
using FilaVirtual.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FilaVirtual.Web.Configuration;

/// <summary>
/// Configuração de injeção de dependência da aplicação.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da camada Application e Infrastructure no contêiner de DI.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <param name="configuration">Configurações da aplicação.</param>
    /// <returns>Coleção de serviços atualizada.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Registra o DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Registra repositórios
        services.AddScoped<ITicketRepository, TicketRepository>();

        // Registra serviços de aplicação
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IWaitTimeEstimator, WaitTimeEstimator>();

        return services;
    }
}
