namespace FilaVirtual.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando um CPF informado não é válido.
/// Utilizada para validar o formato e os dígitos verificadores
/// antes de criar ou atualizar uma participação na fila.
/// </summary>
/// <remarks>
/// Corresponde à regra de negócio RN004 (cliente identificado por CPF válido).
/// Esta exceção é lançada pelo value object <c>Cpf</c> durante a validação.
/// </remarks>
public class InvalidCpfException : DomainException
{
    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="InvalidCpfException"/>
    /// com uma mensagem padrão de erro.
    /// </summary>
    public InvalidCpfException()
        : base("CPF inválido. Verifique os dígitos e tente novamente.")
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="InvalidCpfException"/>
    /// com uma mensagem de erro especificada.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    public InvalidCpfException(string message) : base(message)
    {
    }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="InvalidCpfException"/>
    /// com uma mensagem de erro especificada e uma referência à exceção interna
    /// que é a causa desta exceção.
    /// </summary>
    /// <param name="message">Mensagem que descreve o erro.</param>
    /// <param name="innerException">A exceção que causou a exceção atual.</param>
    public InvalidCpfException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
