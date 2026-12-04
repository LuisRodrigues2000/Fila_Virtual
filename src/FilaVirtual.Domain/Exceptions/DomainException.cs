namespace FilaVirtual.Domain.Exceptions;

/// <summary>
/// Exceção base para todas as violações de regras de negócio do domínio.
/// Deve ser utilizada como classe base para exceções específicas de domínio,
/// garantindo consistência no tratamento de erros e separação clara entre
/// erros de domínio e erros de infraestrutura.
/// </summary>
/// <remarks>
/// Esta classe não deve ser lançada diretamente. Utilize exceções derivadas
/// específicas para cada tipo de violação de regra de negócio.
/// </remarks>
public class DomainException : Exception
{
    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="DomainException"/>.
    /// </summary>
    public DomainException()
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="DomainException"/>
    /// com uma mensagem de erro especificada.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    public DomainException(string message) : base(message)
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="DomainException"/>
    /// com uma mensagem de erro especificada e uma referência à exceção interna
    /// que é a causa desta exceção.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    /// <param name="innerException">A exceção que causou a exceção atual.</param>
    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
