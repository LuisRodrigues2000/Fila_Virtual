using System;

namespace FilaVirtual.Application.DTOs.Responses;

/// <summary>
/// Representa a posição do cliente na fila e o tempo estimado de espera.
/// </summary>
public sealed record QueuePositionResponse
{
    /// <summary>
    /// Número sequencial da senha do cliente.
    /// </summary>
    public long SequenceNumber { get; init; }

    /// <summary>
    /// Posição atual na fila (1 = próximo a ser chamado).
    /// </summary>
    public int Position { get; init; }

    /// <summary>
    /// Quantidade de pessoas aguardando à frente.
    /// </summary>
    public int PeopleAhead { get; init; }

    /// <summary>
    /// Tempo estimado de espera em minutos. 
    /// Null quando não há dados suficientes para calcular.
    /// </summary>
    public int? EstimatedWaitTimeMinutes { get; init; }

    /// <summary>
    /// Situação atual da participação.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Data/hora de entrada na fila (UTC).
    /// </summary>
    public DateTimeOffset EnteredAtUtc { get; init; }
}
