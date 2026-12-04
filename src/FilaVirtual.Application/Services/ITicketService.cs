using FilaVirtual.Application.DTOs.Requests;
using FilaVirtual.Application.DTOs.Responses;

namespace FilaVirtual.Application.Services;

/// <summary>
/// Contrato dos casos de uso da fila virtual.
/// Define as operações disponíveis para ingresso, acompanhamento,
/// chamada e gerenciamento de atendimentos.
/// </summary>
/// <remarks>
/// <para>
/// Fluxo simplificado:
/// <list type="bullet">
///   <item><description>Cliente entra na fila → <c>Waiting</c></description></item>
///   <item><description>Funcionário chama o próximo → <c>Completed</c> (automático)</description></item>
///   <item><description>Cliente ou funcionário cancela → <c>Cancelled</c></description></item>
///   <item><description>Funcionário registra não comparecimento → <c>NoShow</c></description></item>
/// </list>
/// </para>
/// <para>
/// Após qualquer estado terminal, o CPF fica livre para entrar na fila novamente.
/// </para>
/// </remarks>
public interface ITicketService
{
    /// <summary>
    /// Adiciona um cliente à fila.
    /// </summary>
    /// <param name="request">Dados do cliente (nome e CPF).</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Ticket gerado com token de acompanhamento.</returns>
    Task<TicketResponse> JoinQueueAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Consulta um ticket pelo token de acompanhamento.
    /// </summary>
    /// <param name="token">Token único do ticket.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Ticket encontrado ou null.</returns>
    Task<TicketResponse?> GetTicketByTokenAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém a posição na fila e estimativa de espera de um ticket.
    /// </summary>
    /// <param name="token">Token único do ticket.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Posição e tempo estimado, ou null se não encontrado.</returns>
    Task<QueuePositionResponse?> GetQueuePositionAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Chama o próximo cliente da fila (FIFO) e finaliza o atendimento automaticamente.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Ticket chamado, ou null se a fila estiver vazia.</returns>
    Task<TicketResponse?> CallNextAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancela um ticket (pelo cliente ou administrador).
    /// </summary>
    /// <param name="token">Token do ticket.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task CancelTicketAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retorna a fila completa de clientes aguardando (uso administrativo).
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Lista de tickets em espera.</returns>
    Task<IReadOnlyList<TicketResponse>> GetQueueAsync(CancellationToken cancellationToken = default);
}
