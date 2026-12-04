namespace FilaVirtual.Domain.ValueObjects;

using FilaVirtual.Domain.Exceptions;

/// <summary>
/// Value object que representa um CPF válido.
/// Encapsula a validação do CPF e garante que apenas CPFs válidos
/// possam ser utilizados no domínio, protegendo a integridade dos dados.
/// </summary>
/// <remarks>
/// <para>
/// Este value object é imutável e valida o CPF no momento da criação.
/// Se o CPF for inválido, lança <see cref="InvalidCpfException"/>.
/// </para>
/// <para>
/// A validação inclui:
/// </para>
/// <list type="bullet">
/// <item>Remoção de caracteres não numéricos</item>
/// <item>Verificação de comprimento (11 dígitos)</item>
/// <item>Rejeição de sequências repetidas (ex: 111.111.111-11)</item>
/// <item>Cálculo e validação dos dígitos verificadores</item>
/// </list>
/// <para>
/// Regra de negócio: RN004 — Cliente identificado por nome e CPF.
/// </para>
/// </remarks>
public sealed class Cpf : IEquatable<Cpf>
{
    /// <summary>
    /// Valor do CPF formatado (apenas dígitos).
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="Cpf"/>
    /// com o valor do CPF informado, validando-o.
    /// </summary>
    /// <param name="cpf">CPF a ser validado (com ou sem formatação).</param>
    /// <exception cref="InvalidCpfException">Lançada quando o CPF é inválido.</exception>
    public Cpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new InvalidCpfException("CPF não pode ser nulo ou vazio.");
        }

        var digits = ExtractDigits(cpf);

        if (!IsValid(digits))
        {
            throw new InvalidCpfException($"CPF inválido: {cpf}");
        }

        Value = digits;
    }

    /// <summary>
    /// Retorna o CPF formatado como XXX.XXX.XXX-XX.
    /// </summary>
    /// <returns>CPF formatado.</returns>
    public string Format()
    {
        return $"{Value.Substring(0, 3)}.{Value.Substring(3, 3)}.{Value.Substring(6, 3)}-{Value.Substring(9, 2)}";
    }

    /// <summary>
    /// Retorna o CPF mascarado para exibição pública (ex: 123.***.***-00).
    /// Preserva apenas os 3 primeiros e 2 últimos dígitos, em conformidade
    /// com RNF008 (minimização) e RNF009 (não expor CPF completo).
    /// </summary>
    /// <returns>CPF mascarado.</returns>
    public string Mask()
    {
        return $"{Value.Substring(0, 3)}.***.***-{Value.Substring(9, 2)}";
    }

    /// <summary>
    /// Retorna uma representação em string do CPF (apenas dígitos).
    /// </summary>
    /// <returns>CPF sem formatação.</returns>
    public override string ToString()
    {
        return Value;
    }

    /// <summary>
    /// Verifica se este CPF é igual a outro objeto.
    /// </summary>
    /// <param name="obj">Objeto a ser comparado.</param>
    /// <returns>True se os CPFs forem iguais; caso contrário, false.</returns>
    public override bool Equals(object? obj)
    {
        return Equals(obj as Cpf);
    }

    /// <summary>
    /// Verifica se este CPF é igual a outro CPF.
    /// </summary>
    /// <param name="other">Outro CPF a ser comparado.</param>
    /// <returns>True se os CPFs forem iguais; caso contrário, false.</returns>
    public bool Equals(Cpf? other)
    {
        if (other is null)
        {
            return false;
        }

        return Value == other.Value;
    }

    /// <summary>
    /// Retorna o código hash do CPF.
    /// </summary>
    /// <returns>Código hash.</returns>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// Operador de igualdade entre dois CPFs.
    /// </summary>
    /// <param name="left">CPF à esquerda.</param>
    /// <param name="right">CPF à direita.</param>
    /// <returns>True se os CPFs forem iguais; caso contrário, false.</returns>
    public static bool operator ==(Cpf? left, Cpf? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    /// <summary>
    /// Operador de desigualdade entre dois CPFs.
    /// </summary>
    /// <param name="left">CPF à esquerda.</param>
    /// <param name="right">CPF à direita.</param>
    /// <returns>True se os CPFs forem diferentes; caso contrário, false.</returns>
    public static bool operator !=(Cpf? left, Cpf? right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Extrai apenas os dígitos numéricos de uma string.
    /// </summary>
    /// <param name="input">String de entrada.</param>
    /// <returns>String contendo apenas dígitos.</returns>
    private static string ExtractDigits(string input)
    {
        return new string(input.Where(char.IsDigit).ToArray());
    }

    /// <summary>
    /// Valida se uma string de dígitos representa um CPF válido.
    /// </summary>
    /// <param name="digits">String contendo apenas dígitos do CPF.</param>
    /// <returns>True se o CPF for válido; caso contrário, false.</returns>
    private static bool IsValid(string digits)
    {
        if (digits.Length != 11)
        {
            return false;
        }

        // Rejeita sequências repetidas (ex: 111.111.111-11)
        if (digits.Distinct().Count() == 1)
        {
            return false;
        }

        // Valida primeiro dígito verificador
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += (digits[i] - '0') * (10 - i);
        }

        int remainder = sum % 11;
        int firstDigit = remainder < 2 ? 0 : 11 - remainder;

        if (digits[9] - '0' != firstDigit)
        {
            return false;
        }

        // Valida segundo dígito verificador
        sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum += (digits[i] - '0') * (11 - i);
        }

        remainder = sum % 11;
        int secondDigit = remainder < 2 ? 0 : 11 - remainder;

        return digits[10] - '0' == secondDigit;
    }
}
