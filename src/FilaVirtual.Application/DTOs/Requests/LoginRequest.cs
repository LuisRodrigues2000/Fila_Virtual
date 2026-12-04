using System.ComponentModel.DataAnnotations;

namespace FilaVirtual.Application.DTOs.Requests;

/// <summary>
/// Representa a requisição de autenticação de um funcionário.
/// </summary>
public sealed record LoginRequest
{
    /// <summary>
    /// Nome de usuário (e-mail ou login) do funcionário.
    /// </summary>
    [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome de usuário deve ter no máximo 100 caracteres.")]
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// Senha do funcionário.
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres.")]
    public string Password { get; init; } = string.Empty;
}
