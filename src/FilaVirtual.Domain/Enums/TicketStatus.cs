// Arquivo: src/FilaVirtual.Domain/Enums/TicketStatus.cs

namespace FilaVirtual.Domain.Enums;

/// <summary>
/// Representa os possíveis estados de uma participação na fila.
/// Cada valor numérico é mapeado diretamente para a coluna <c>TINYINT</c> no banco de dados,
/// portanto a sequência não deve ser alterada sem revisão das migrations e dos dados existentes.
/// </summary>
/// <remarks>
/// Os estados se dividem em duas categorias:
/// <list type="bullet">
///   <item><description><b>Ativos:</b> <see cref="Waiting"/> e <see cref="InService"/> — o cliente ainda está no sistema.</description></item>
///   <item><description><b>Encerrados (terminais):</b> <see cref="Completed"/>, <see cref="Cancelled"/> e <see cref="NoShow"/> — o ciclo acabou e não pode ser revertido.</description></item>
/// </list>
/// </remarks>
public enum TicketStatus : byte
{
    /// <summary>
    /// Cliente na fila aguardando ser chamado.
    /// </summary>
    Waiting = 0,

    /// <summary>
    /// Cliente sendo atendido no momento.
    /// Apenas uma participação pode estar neste estado por vez no sistema.
    /// </summary>
    InService = 1,

    /// <summary>
    /// Atendimento finalizado com sucesso. Estado terminal.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Participação cancelada (pelo cliente ou por funcionário). Estado terminal.
    /// </summary>
    Cancelled = 3,

}
