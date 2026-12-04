using System.ComponentModel.DataAnnotations;

namespace FilaVirtual.Application.DTOs.Requests;

/// <summary>
/// Representa a requisição para criar uma nova participação na fila.
/// </summary>
public sealed record CreateTicketRequest
{
    /// <summary>
    /// Nome completo do cliente que deseja ingressar na fila.
    /// </summary>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>
    /// CPF do cliente (apenas números ou formatado).
    /// O sistema normaliza antes de validar.
    /// </summary>
    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [StringLength(14, MinimumLength = 11, ErrorMessage = "CPF inválido.")]
    public string Cpf { get; init; } = string.Empty;
}
