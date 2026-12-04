namespace FilaVirtual.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma participação (ticket) não é encontrada
/// no repositório, seja por busca via token de acompanhamento ou por identificador.
/// </summary>
/// <remarks>
/// Esta exceção indica que o recurso solicitado não existe ou foi removido.
/// Deve resultar em resposta HTTP 404 Not Found nas camadas superiores.
/// </remarks>
public class TicketNotFoundException : DomainException
{
    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="TicketNotFoundException"/>
    /// com uma mensagem de erro padrão.
    /// </summary>
    public TicketNotFoundException()
        : base("Participação não encontrada.")
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="TicketNotFoundException"/>
    /// com uma mensagem de erro especificada.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    public TicketNotFoundException(string message) : base(message)
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="TicketNotFoundException"/>
    /// com uma mensagem de erro especificada e uma referência à exceção interna
    /// que é a causa desta exceção.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    /// <param name="innerException">A exceção que causou a exceção atual.</param>
    public TicketNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
