namespace FilaVirtual.Infrastructure.Seed;

using FilaVirtual.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Responsável por popular o banco de dados com dados iniciais necessários
/// para o funcionamento do sistema (roles e usuários administrativos).
/// </summary>
/// <remarks>
/// <para>
/// Executado automaticamente durante a inicialização da aplicação, antes de
/// <c>app.Run()</c>. Garante que o ambiente esteja pronto para uso sem
/// intervenção manual, facilitando demonstrações e a apresentação à banca.
/// </para>
/// <para>
/// O método é idempotente: se o usuário e a role já existirem, nada é criado
/// novamente. Isso permite executar a aplicação múltiplas vezes sem duplicar dados.
/// </para>
/// <para>
/// <strong>Credenciais padrão criadas:</strong>
/// <list type="bullet">
/// <item>Username: <c>funcionario</c></item>
/// <item>Password: <c>Fila@2026!</c></item>
/// <item>Role: <c>Funcionario</c></item>
/// </list>
/// </para>
/// <para>
/// <strong>Atenção:</strong> em ambiente de produção, estas credenciais devem
/// ser substituídas por valores seguros e armazenados em variáveis de ambiente
/// ou em um cofre de segredos (ex: Azure Key Vault).
/// </para>
/// </remarks>
public static class DbSeeder
{
    /// <summary>
    /// Username padrão do funcionário administrativo.
    /// </summary>
    public const string DefaultUsername = "funcionario";

    /// <summary>
    /// Senha padrão do funcionário administrativo.
    /// </summary>
    /// <remarks>
    /// Em produção, este valor deve vir de variável de ambiente ou cofre de segredos.
    /// </remarks>
    public const string DefaultPassword = "Fila@2026!";

    /// <summary>
    /// Nome da role administrativa padrão.
    /// </summary>
    public const string FuncionarioRole = "Funcionario";

    /// <summary>
    /// Executa o seed de dados iniciais (roles e usuário funcionário).
    /// </summary>
    /// <param name="serviceProvider">Provedor de serviços da aplicação.</param>
    /// <returns>Task representando a operação assíncrona.</returns>
    /// <remarks>
    /// Método idempotente: pode ser chamado múltiplas vezes sem efeitos colaterais.
    /// </remarks>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        // Cria a role "Funcionario" se não existir
        if (!await roleManager.RoleExistsAsync(FuncionarioRole))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(FuncionarioRole));

            if (result.Succeeded)
            {
                logger.LogInformation("Role '{Role}' criada com sucesso.", FuncionarioRole);
            }
            else
            {
                logger.LogError("Erro ao criar role '{Role}': {Errors}",
                    FuncionarioRole, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            logger.LogInformation("Role '{Role}' já existe. Nenhuma ação necessária.", FuncionarioRole);
        }

        // Cria o usuário "funcionario" se não existir
        var existingUser = await userManager.FindByNameAsync(DefaultUsername);

        if (existingUser is null)
        {
            var user = new IdentityUser
            {
                UserName = DefaultUsername,
                Email = "funcionario@filavirtual.local",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, DefaultPassword);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, FuncionarioRole);
                logger.LogInformation("Usuário '{Username}' criado com sucesso e associado à role '{Role}'.",
                    DefaultUsername, FuncionarioRole);
            }
            else
            {
                logger.LogError("Erro ao criar usuário '{Username}': {Errors}",
                    DefaultUsername, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            logger.LogInformation("Usuário '{Username}' já existe. Nenhuma ação necessária.", DefaultUsername);
        }
    }
}
