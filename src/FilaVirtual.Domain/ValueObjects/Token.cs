namespace FilaVirtual.Domain.ValueObjects;

using System.Security.Cryptography;
using FilaVirtual.Domain.Exceptions;

/// <summary>
/// Value object que representa um token de acompanhamento único e imprevisível.
/// Utilizado pelo cliente para consultar sua posição na fila sem necessidade de login,
/// garantindo privacidade e segurança conforme RNF009.
/// </summary>
/// <remarks>
/// <para>
/// Este value object é imutável e o token é gerado com aleatoriedade criptográfica
/// (18 bytes = 144 bits de entropia), codificado em Base64URL para uso seguro em URLs.
/// </para>
/// <para>
/// Regra de negócio: RN005 — Token de acompanhamento único e imprevisível.
/// </para>
/// </remarks>
public sealed class Token : IEquatable<Token>
{
    /// <summary>
    /// Quantidade de bytes aleatórios utilizados na geração do token.
    /// 18 bytes resultam em 24 caracteres Base64URL (144 bits de entropia).
    /// </summary>
    private const int ByteLength = 18;

    /// <summary>
    /// Valor do token (24 caracteres Base64URL).
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Inicializa uma nova instância da classe <see cref="Token"/>
    /// com o valor informado, normalizando e validando-o.
    /// </summary>
    /// <param name="value">Valor do token a ser validado.</param>
    /// <exception cref="DomainException">
    /// Lançada quando o token é nulo, vazio ou possui formato inválido.
    /// </exception>
    public Token(string value)
    {
        // Normaliza a entrada removendo espaços e quebras de linha acidentais
        // (comum ao colar tokens no Swagger ou em terminais).
        value = value?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Token não pode ser nulo ou vazio.");
        }

        if (value.Length != 24)
        {
            throw new DomainException($"Token deve possuir 24 caracteres. Valor recebido: {value.Length} caracteres.");
        }

        Value = value;
    }

    /// <summary>
    /// Gera um novo token imprevisível usando aleatoriedade criptográfica.
    /// </summary>
    /// <returns>Nova instância de <see cref="Token"/> com 24 caracteres Base64URL.</returns>
    /// <exception cref="DomainException">Lançada se a geração aleatória falhar.</exception>
    public static Token Generate()
    {
        var bytes = new byte[ByteLength];

        try
        {
            RandomNumberGenerator.Fill(bytes);
        }
        catch (Exception ex)
        {
            throw new DomainException("Não foi possível gerar o token de acompanhamento.", ex);
        }

        return new Token(ToBase64Url(bytes));
    }

    /// <summary>
    /// Retorna a representação em string do token.
    /// </summary>
    /// <returns>Token em formato string.</returns>
    public override string ToString()
    {
        return Value;
    }

    /// <summary>
    /// Verifica se este token é igual a outro objeto.
    /// </summary>
    /// <param name="obj">Objeto a ser comparado.</param>
    /// <returns>True se os tokens forem iguais; caso contrário, false.</returns>
    public override bool Equals(object? obj)
    {
        return Equals(obj as Token);
    }

    /// <summary>
    /// Verifica se este token é igual a outro token.
    /// </summary>
    /// <param name="other">Outro token a ser comparado.</param>
    /// <returns>True se os tokens forem iguais; caso contrário, false.</returns>
    public bool Equals(Token? other)
    {
        if (other is null)
        {
            return false;
        }

        return Value == other.Value;
    }

    /// <summary>
    /// Retorna o código hash do token.
    /// </summary>
    /// <returns>Código hash.</returns>
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    /// <summary>
    /// Operador de igualdade entre dois tokens.
    /// </summary>
    /// <param name="left">Token à esquerda.</param>
    /// <param name="right">Token à direita.</param>
    /// <returns>True se os tokens forem iguais; caso contrário, false.</returns>
    public static bool operator ==(Token? left, Token? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    /// <summary>
    /// Operador de desigualdade entre dois tokens.
    /// </summary>
    /// <param name="left">Token à esquerda.</param>
    /// <param name="right">Token à direita.</param>
    /// <returns>True se os tokens forem diferentes; caso contrário, false.</returns>
    public static bool operator !=(Token? left, Token? right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Codifica um array de bytes em Base64URL (sem padding, caracteres seguros para URL).
    /// </summary>
    /// <param name="bytes">Array de bytes a ser codificado.</param>
    /// <returns>String codificada em Base64URL.</returns>
    private static string ToBase64Url(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
