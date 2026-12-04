using System;

namespace FilaVirtual.Application.DTOs.Responses;

/// <summary>
/// Representa os dados de uma participação na fila retornados pela aplicação.
/// </summary>
public sealed record TicketResponse
{
    /// <summary>
    /// Identificador único da participação.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Número sequencial da senha na fila.
    /// </summary>
    public long SequenceNumber { get; init; }

    /// <summary>
    /// Nome do cliente.
    /// </summary>
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>
    /// CPF do cliente mascarado para exibição (ex: 123.***.***-00).
    /// </summary>
    public string MaskedCpf { get; init; } = string.Empty;

    /// <summary>
    /// Token secreto de acompanhamento. 
    /// Só é preenchido no momento da emissão da senha.
    /// </summary>
    public string? Token { get; init; }

    /// <summary>
    /// Situação atual da participação (Waiting, Completed, Cancelled, NoShow).
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Data/hora de entrada na fila (UTC).
    /// </summary>
    public DateTimeOffset EnteredAtUtc { get; init; }

    /// <summary>
    /// Data/hora em que o cliente foi chamado (UTC), se houver.
    /// </summary>
    public DateTimeOffset? CalledAtUtc { get; init; }

    /// <summary>
    /// Data/hora de conclusão do atendimento (UTC), se houver.
    /// </summary>
    public DateTimeOffset? CompletedAtUtc { get; init; }

    /// <summary>
    /// Data/hora de cancelamento (UTC), se houver.
    /// </summary>
    public DateTimeOffset? CancelledAtUtc { get; init; }
}
