namespace FilaVirtual.Domain.Entities;

using FilaVirtual.Domain.Enums;
using FilaVirtual.Domain.Exceptions;
using FilaVirtual.Domain.ValueObjects;

/// <summary>
/// Entidade de domínio que representa uma participação na fila de atendimento.
/// Encapsula o ciclo de vida completo do ticket, desde a emissão até a finalização
/// ou cancelamento, garantindo a consistência da máquina de estados.
/// </summary>
/// <remarks>
/// <para>Regras de negócio associadas:</para>
/// <list type="bullet">
/// <item>RN002 — Apenas uma participação Waiting por CPF (garantida externamente via repositório)</item>
/// <item>RN004 — Cliente identificado por nome e CPF</item>
/// <item>RN005 — Token de acompanhamento único e imprevisível</item>
/// </list>
/// </remarks>
public class Ticket : IEquatable<Ticket>
{
    /// <summary>
    /// Identificador único do ticket.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Nome do cliente (máximo 100 caracteres).
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// CPF do cliente (value object validado).
    /// </summary>
    public Cpf Cpf { get; private set; }

    /// <summary>
    /// Token único e imprevisível para acompanhamento do cliente.
    /// </summary>
    public Token Token { get; private set; }

    /// <summary>
    /// Status atual do ticket na máquina de estados.
    /// </summary>
    public TicketStatus Status { get; private set; }

    /// <summary>
    /// Número sequencial da fila (visível para o cliente e funcionário).
    /// </summary>
    public int SequenceNumber { get; private set; }

    /// <summary>
    /// Data e hora de criação do ticket (UTC).
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Data e hora em que o cliente foi chamado para atendimento (UTC).
    /// </summary>
    public DateTime? CalledAt { get; private set; }

    /// <summary>
    /// Data e hora de conclusão do atendimento (UTC).
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Data e hora de cancelamento da participação (UTC).
    /// </summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>
    /// Indica se o ticket representa uma participação ativa na fila.
    /// Status ativo: <see cref="TicketStatus.Waiting"/>.
    /// </summary>
    public bool IsActive => Status == TicketStatus.Waiting;

    /// <summary>
    /// Construtor protegido para uso do Entity Framework Core.
    /// </summary>
    protected Ticket()
    {
        Id = Guid.Empty;
        Name = string.Empty;
        Cpf = null!;       // EF Core preenche via reflection após construir a instância
        Token = null!;     // EF Core preenche via reflection após construir a instância
        Status = TicketStatus.Waiting;
        SequenceNumber = 0;
        CreatedAt = DateTime.MinValue;
        RowVersion = Array.Empty<byte>();
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="Ticket"/>.
    /// </summary>
    /// <param name="name">Nome do cliente.</param>
    /// <param name="cpf">CPF validado do cliente.</param>
    /// <param name="sequenceNumber">Número sequencial na fila.</param>
    /// <exception cref="ArgumentException">Lançada quando o nome é nulo, vazio ou excede 100 caracteres.</exception>
    /// <exception cref="ArgumentNullException">Lançada quando o CPF é nulo.</exception>
    public Ticket(string name, Cpf cpf, int sequenceNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Nome não pode ser nulo ou vazio.", nameof(name));
        }

        if (name.Length > 100)
        {
            throw new ArgumentException("Nome não pode exceder 100 caracteres.", nameof(name));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
        Token = Token.Generate();
        Status = TicketStatus.Waiting;
        SequenceNumber = sequenceNumber;
        CreatedAt = DateTime.UtcNow;
        RowVersion = Array.Empty<byte>();
    }

    /// <summary>
    /// Transiciona o ticket de <see cref="TicketStatus.Waiting"/> para <see cref="TicketStatus.Completed"/>.
    /// Representa o momento em que o cliente é chamado pelo funcionário e o atendimento é finalizado.
    /// </summary>
    /// <exception cref="InvalidTicketTransitionException">
    /// Lançada quando o ticket não está no status <see cref="TicketStatus.Waiting"/>.
    /// </exception>
    public void CallAndComplete()
    {
        if (Status != TicketStatus.Waiting)
        {
            throw new InvalidTicketTransitionException(Status, TicketStatus.Completed);
        }

        Status = TicketStatus.Completed;
        CalledAt = DateTime.UtcNow;
        CompletedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancela a participação do cliente na fila.
    /// Permitido apenas quando o status é <see cref="TicketStatus.Waiting"/>.
    /// </summary>
    /// <exception cref="InvalidTicketTransitionException">
    /// Lançada quando o ticket não está em um status ativo.
    /// </exception>
    public void CancelByCustomer()
    {
        if (!IsActive)
        {
            throw new InvalidTicketTransitionException(Status, TicketStatus.Cancelled);
        }

        Status = TicketStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancela a participação do cliente na fila por ação de funcionário autorizado.
    /// Permitido apenas quando o status é <see cref="TicketStatus.Waiting"/>.
    /// </summary>
    /// <exception cref="InvalidTicketTransitionException">
    /// Lançada quando o ticket não está em um status ativo.
    /// </exception>
    public void CancelByStaff()
    {
        if (!IsActive)
        {
            throw new InvalidTicketTransitionException(Status, TicketStatus.Cancelled);
        }

        Status = TicketStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Versão de linha para controle otimista de concorrência (RowVersion).
    /// Gerenciado pelo banco de dados; não deve ser modificado manualmente.
    /// </summary>
    public byte[] RowVersion { get; private set; }

    /// <summary>
    /// Retorna o número sequencial formatado para exibição (ex: "005").
    /// </summary>
    /// <returns>Representação formatada do número sequencial.</returns>
    public string FormattedSequence()
    {
        return SequenceNumber.ToString("D3");
    }

    /// <summary>
    /// Retorna uma representação em string do ticket.
    /// </summary>
    /// <returns>String com ID e nome do cliente.</returns>
    public override string ToString()
    {
        return $"Ticket {Id} — {Name}";
    }

    /// <summary>
    /// Verifica se este ticket é igual a outro objeto.
    /// </summary>
    /// <param name="obj">Objeto a ser comparado.</param>
    /// <returns>True se forem iguais; caso contrário, false.</returns>
    public override bool Equals(object? obj)
    {
        return Equals(obj as Ticket);
    }

    /// <summary>
    /// Verifica se este ticket é igual a outro ticket com base no <see cref="Id"/>.
    /// </summary>
    /// <param name="other">Outro ticket a ser comparado.</param>
    /// <returns>True se os IDs forem iguais; caso contrário, false.</returns>
    public bool Equals(Ticket? other)
    {
        if (other is null)
        {
            return false;
        }

        return Id == other.Id;
    }

    /// <summary>
    /// Retorna o código hash do ticket baseado no <see cref="Id"/>.
    /// </summary>
    /// <returns>Código hash.</returns>
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    /// <summary>
    /// Operador de igualdade entre dois tickets.
    /// </summary>
    /// <param name="left">Ticket à esquerda.</param>
    /// <param name="right">Ticket à direita.</param>
    /// <returns>True se os tickets forem iguais; caso contrário, false.</returns>
    public static bool operator ==(Ticket? left, Ticket? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    /// <summary>
    /// Operador de desigualdade entre dois tickets.
    /// </summary>
    /// <param name="left">Ticket à esquerda.</param>
    /// <param name="right">Ticket à direita.</param>
    /// <returns>True se os tickets forem diferentes; caso contrário, false.</returns>
    public static bool operator !=(Ticket? left, Ticket? right)
    {
        return !(left == right);
    }
}
