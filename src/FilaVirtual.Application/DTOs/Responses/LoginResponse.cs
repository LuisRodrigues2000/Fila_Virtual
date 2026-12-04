namespace FilaVirtual.Application.DTOs.Responses;

/// <summary>
/// Representa a resposta de autenticação bem-sucedida.
/// </summary>
public sealed record LoginResponse
{
    /// <summary>
    /// Token JWT para autenticação em endpoints protegidos.
    /// </summary>
    public required string Token { get; init; }

    /// <summary>
    /// Nome de usuário autenticado.
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// Data e hora de expiração do token (UTC).
    /// </summary>
    public DateTime ExpiresAt { get; init; }
}
