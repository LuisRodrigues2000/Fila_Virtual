namespace FilaVirtual.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando um cliente tenta ingressar na fila com um CPF
/// que já possui uma participação ativa (status Waiting ou InService).
/// </summary>
/// <remarks>
/// Esta exceção garante o cumprimento da regra de negócio RN001:
/// apenas uma participação ativa por CPF.
/// </remarks>
public class DuplicateActiveTicketException : DomainException
{
    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="DuplicateActiveTicketException"/>
    /// com uma mensagem de erro padrão.
    /// </summary>
    public DuplicateActiveTicketException()
        : base("Já existe uma participação ativa para este CPF.")
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="DuplicateActiveTicketException"/>
    /// com uma mensagem de erro especificada.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    public DuplicateActiveTicketException(string message) : base(message)
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="DuplicateActiveTicketException"/>
    /// com uma mensagem de erro especificada e uma referência à exceção interna
    /// que é a causa desta exceção.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    /// <param name="innerException">A exceção que causou a exceção atual.</param>
    public DuplicateActiveTicketException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
