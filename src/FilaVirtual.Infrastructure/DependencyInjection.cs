namespace FilaVirtual.Infrastructure;

using FilaVirtual.Application.Interfaces;
using FilaVirtual.Application.Services;
using FilaVirtual.Infrastructure.Data;
using FilaVirtual.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Configuração de injeção de dependência da camada Infrastructure.
/// Registra DbContext, repositórios e serviços de infraestrutura.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços de infraestrutura (DbContext e repositórios) no contêiner de DI.
    /// </summary>
    /// <param name="services">Coleção de serviços.</param>
    /// <param name="connectionString">String de conexão com o banco de dados.</param>
    /// <returns>Coleção de serviços atualizada.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Registra o DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Registra repositórios
        services.AddScoped<ITicketRepository, TicketRepository>();

        return services;
    }
}
