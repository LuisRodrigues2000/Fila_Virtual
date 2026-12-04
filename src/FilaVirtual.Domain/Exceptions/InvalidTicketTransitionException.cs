namespace FilaVirtual.Domain.Exceptions;

using FilaVirtual.Domain.Enums;

/// <summary>
/// Exceção lançada quando uma tentativa de transição entre status de um ticket
/// viola a máquina de estados definida pelas regras de negócio.
/// </summary>
/// <remarks>
/// Regra de negócio: transições de status devem seguir o fluxo válido
/// Waiting → InService → Completed, ou cancelamentos a partir de status ativos.
/// </remarks>
public class InvalidTicketTransitionException : DomainException
{
    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="InvalidTicketTransitionException"/>.
    /// </summary>
    public InvalidTicketTransitionException()
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="InvalidTicketTransitionException"/>
    /// com uma mensagem de erro especificada.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    public InvalidTicketTransitionException(string message) : base(message)
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="InvalidTicketTransitionException"/>
    /// com uma mensagem de erro especificada e uma referência à exceção interna
    /// que é a causa desta exceção.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    /// <param name="innerException">A exceção que causou a exceção atual.</param>
    public InvalidTicketTransitionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Inicializa uma nova instância informando os status de origem e destino
    /// que causaram a violação da transição.
    /// </summary>
    /// <param name="fromStatus">Status atual do ticket.</param>
    /// <param name="toStatus">Status de destino desejado.</param>
    public InvalidTicketTransitionException(string fromStatus, string toStatus)
        : base($"Transição de status inválida de '{fromStatus}' para '{toStatus}'.")
    {
    }

    /// <summary>
    /// Inicializa uma nova instância informando os status de origem e destino
    /// como enums <see cref="TicketStatus"/>.
    /// </summary>
    /// <param name="fromStatus">Status atual do ticket.</param>
    /// <param name="toStatus">Status de destino desejado.</param>
    public InvalidTicketTransitionException(TicketStatus fromStatus, TicketStatus toStatus)
        : this(fromStatus.ToString(), toStatus.ToString())
    {
    }
}
