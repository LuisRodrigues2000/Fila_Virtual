namespace FilaVirtual.Infrastructure.Data;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FilaVirtual.Domain.Entities;
using FilaVirtual.Domain.ValueObjects;

/// <summary>
/// Contexto do Entity Framework Core responsável pelo acesso ao banco de dados
/// e mapeamento das entidades de domínio para o modelo relacional.
/// </summary>
/// <remarks>
/// <para>
/// Este DbContext centraliza toda a configuração de persistência da camada Infrastructure,
/// mantendo a Domain livre de dependências de infraestrutura.
/// </para>
/// <para>
/// Configurações principais:
/// <list type="bullet">
/// <item>Mapeamento da entidade <see cref="Ticket"/></item>
/// <item>Conversão de value objects (Cpf, Token) para tipos primitivos</item>
/// <item>Índices únicos para garantir regras de negócio no banco (RN001, RN005)</item>
/// <item>RowVersion para controle otimista de concorrência (D10)</item>
/// </list>
/// </para>
/// </remarks>
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    /// <summary>
    /// Conjunto de dados que representa as participações na fila (tabela Tickets).
    /// </summary>
    public DbSet<Ticket> Tickets => Set<Ticket>();

    /// <summary>
    /// Inicializa uma nova instância do <see cref="AppDbContext"/>
    /// com as opções de configuração informadas (string de conexão, etc.).
    /// </summary>
    /// <param name="options">Opções de configuração do DbContext.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Configura o modelo de dados (mapeamentos, índices, conversões)
    /// durante a construção do modelo pelo EF Core.
    /// </summary>
    /// <param name="modelBuilder">Construtor do modelo de dados.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureTicket(modelBuilder);
    }

    /// <summary>
    /// Configura a entidade <see cref="Ticket"/> e seus respectivos
    /// mapeamentos para o banco de dados relacional.
    /// </summary>
    /// <param name="modelBuilder">Construtor do modelo de dados.</param>
    private static void ConfigureTicket(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            // Nome da tabela
            entity.ToTable("Tickets");

            // Chave primária
            entity.HasKey(t => t.Id);

            // Nome do cliente — mapeado para CustomerName no banco (alinhamento com DER)
            entity.Property(t => t.Name)
                .HasColumnName("CustomerName")
                .HasMaxLength(100)
                .IsRequired();

            // CPF — value object convertido para string (apenas dígitos)
            entity.Property(t => t.Cpf)
                .HasConversion(
                    cpf => cpf.Value,
                    value => new Cpf(value))
                .HasColumnName("Cpf")
                .HasMaxLength(11)
                .IsRequired();

            // Token — value object convertido para string
            entity.Property(t => t.Token)
                .HasConversion(
                    token => token.Value,
                    value => new Token(value))
                .HasColumnName("Token")
                .HasMaxLength(64)
                .IsRequired();

            // Status armazenado como string para legibilidade no banco
            entity.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Número sequencial visível ao cliente
            entity.Property(t => t.SequenceNumber)
                .IsRequired();

            // Datas do ciclo de vida
            entity.Property(t => t.CreatedAt)
                .HasColumnName("EnteredAtUtc")
                .IsRequired();

            entity.Property(t => t.CalledAt)
                .HasColumnName("ServiceStartedAtUtc");

            entity.Property(t => t.CompletedAt)
                .HasColumnName("CompletedAtUtc");

            entity.Property(t => t.CancelledAt)
                .HasColumnName("CancelledAtUtc");

            // RowVersion — controle otimista de concorrência (D10)
            entity.Property(t => t.RowVersion)
                .IsRowVersion();

            // Índice único no Token (RN005 — imprevisível e único)
            entity.HasIndex(t => t.Token)
                .IsUnique()
                .HasDatabaseName("IX_Tickets_Token_Unique");

            // Índice único filtrado no CPF para participações em espera (RN001)
            // Garante que não existam dois CPFs em espera simultaneamente no banco
            entity.HasIndex(t => t.Cpf)
                .IsUnique()
                .HasFilter("[Status] = 'Waiting'")
                .HasDatabaseName("IX_Tickets_Cpf_Waiting_Unique");
        });
    }
}
