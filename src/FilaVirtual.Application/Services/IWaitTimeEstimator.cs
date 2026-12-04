namespace FilaVirtual.Application.Services;

/// <summary>
/// Contrato para estimativa de tempo de espera na fila.
/// </summary>
public interface IWaitTimeEstimator
{
    /// <summary>
    /// Estima o tempo de espera em minutos com base no histórico de chamadas e na posição do cliente.
    /// </summary>
    /// <param name="peopleAhead">Quantidade de pessoas à frente do cliente na fila.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Tempo estimado em minutos, ou null se não houver dados suficientes.</returns>
    Task<int?> EstimateAsync(int peopleAhead, CancellationToken cancellationToken = default);
}
