namespace FilaVirtual.Application.Interfaces;

using FilaVirtual.Domain.Entities;

/// <summary>
/// Contrato para persistência e consulta de participações na fila.
/// </summary>
public interface ITicketRepository
{
    /// <summary>
    /// Adiciona uma nova participação na fila.
    /// </summary>
    /// <param name="ticket">Entidade a ser persistida.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca uma participação pelo token de acompanhamento.
    /// </summary>
    /// <param name="token">Token secreto e único.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Ticket encontrado ou null.</returns>
    Task<Ticket?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca uma participação ativa (Waiting ou InService) pelo CPF.
    /// </summary>
    /// <param name="cpf">CPF normalizado (apenas dígitos).</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Ticket ativo encontrado ou null.</returns>
    Task<Ticket?> GetActiveByCpfAsync(string cpf, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém todos os tickets em espera, ordenados por data de entrada (FIFO).
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Lista de tickets em espera.</returns>
    Task<IEnumerable<Ticket>> GetWaitingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém os últimos N tickets encerrados (Completed), ordenados por data de chamada descendente.
    /// Utilizado para cálculo de estimativa de tempo de espera.
    /// </summary>
    /// <param name="limit">Quantidade máxima de tickets a retornar.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Lista de tickets Completed ordenados por CalledAt descendente.</returns>
    Task<IEnumerable<Ticket>> GetRecentCompletedAsync(int limit, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém o maior número sequencial já utilizado na fila.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Maior número sequencial ou 0 se a fila estiver vazia.</returns>
    Task<long> GetMaxSequenceNumberAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Atualiza uma participação existente.
    /// </summary>
    /// <param name="ticket">Entidade a ser atualizada.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);
}
