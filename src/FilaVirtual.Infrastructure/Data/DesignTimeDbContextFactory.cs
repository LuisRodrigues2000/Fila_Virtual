namespace FilaVirtual.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Fábrica responsável pela criação do <see cref="AppDbContext"/> em tempo de design.
/// Permite que as migrations sejam geradas e aplicadas sem dependência do host da aplicação Web.
/// </summary>
/// <remarks>
/// Utilizada automaticamente pelo comando <c>dotnet ef migrations add</c> e <c>dotnet ef database update</c>.
/// A connection string é obtida da variável de ambiente <c>FILA_VIRTUAL_CONNECTION_STRING</c>
/// ou utiliza o LocalDB padrão de desenvolvimento como fallback.
/// </remarks>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    /// <summary>
    /// Cria uma instância do <see cref="AppDbContext"/> para uso pelo design-time tooling do EF Core.
    /// </summary>
    /// <param name="args">Argumentos passados pela ferramenta de linha de comando (não utilizados).</param>
    /// <returns>Instância configurada de <see cref="AppDbContext"/>.</returns>
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("FILA_VIRTUAL_CONNECTION_STRING")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=FilaVirtualDb;Trusted_Connection=True;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name);
        });

        return new AppDbContext(optionsBuilder.Options);
    }
}
