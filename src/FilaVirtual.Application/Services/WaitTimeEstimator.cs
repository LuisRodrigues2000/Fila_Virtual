using FilaVirtual.Domain.Entities;
using FilaVirtual.Application.Interfaces;

namespace FilaVirtual.Application.Services;

/// <summary>
/// Estimador de tempo de espera baseado na mediana dos intervalos entre chamadas.
/// </summary>
/// <remarks>
/// <para>
/// A estimativa considera o ritmo histórico de chamadas das senhas e a quantidade
/// de pessoas à frente do cliente, seguindo a regra de negócio RN011.
/// </para>
/// <para>
/// Parâmetros do algoritmo:
/// <list type="bullet">
/// <item><description>WindowSize (Janela): 10 — últimos 10 intervalos válidos considerados.</description></item>
/// <item><description>MinimumSamples (Mínimo de amostras): 3 — abaixo disso retorna null.</description></item>
/// <item><description>InactivityThresholdMinutes (Limiar de inatividade): 30 — intervalos maiores são descartados (pausas, fechamento, ausência).</description></item>
/// <item><description>MinimumEstimateMinutes (Mínimo estimado): 1 — piso para o caso do cliente ser o primeiro da fila.</description></item>
/// </list>
/// </para>
/// </remarks>
public sealed class WaitTimeEstimator : IWaitTimeEstimator
{
    private const int WindowSize = 10;
    private const int MinimumSamples = 3;
    private const int InactivityThresholdMinutes = 30;
    private const int MinimumEstimateMinutes = 1;

    private readonly ITicketRepository _repository;

    /// <summary>
    /// Inicializa uma nova instância do <see cref="WaitTimeEstimator"/>.
    /// </summary>
    /// <param name="repository">Repositório de tickets para histórico.</param>
    /// <exception cref="ArgumentNullException">Lançada quando o repositório é nulo.</exception>
    public WaitTimeEstimator(ITicketRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Estima o tempo de espera em minutos para um cliente na posição informada.
    /// </summary>
    /// <param name="peopleAhead">Quantidade de pessoas à frente do cliente.</param>
    /// <param name="cancellationToken">Token de cancelamento da operação.</param>
    /// <returns>Tempo estimado em minutos, ou <c>null</c> quando não há dados suficientes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Lançada quando peopleAhead é negativo.</exception>
    public async Task<int?> EstimateAsync(int peopleAhead, CancellationToken cancellationToken = default)
    {
        if (peopleAhead < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(peopleAhead), "Pessoas à frente não pode ser negativo.");
        }

        // Busca os últimos N tickets Completed (janela de histórico)
        var completed = (await _repository.GetRecentCompletedAsync(WindowSize + 1, cancellationToken)).ToList();

        // Calcula os intervalos válidos entre chamadas consecutivas
        var intervals = BuildValidIntervals(completed, DateTime.UtcNow);

        // Se não há amostras suficientes, retorna null
        if (intervals.Count < MinimumSamples)
        {
            return null;
        }

        // Calcula a mediana dos intervalos
        var medianMinutes = Median(intervals);

        // Caso o cliente seja o primeiro da fila
        if (peopleAhead == 0)
        {
            var lastCall = completed.OrderByDescending(t => t.CalledAt).FirstOrDefault()?.CalledAt;

            if (lastCall.HasValue)
            {
                var elapsedMinutes = (DateTime.UtcNow - lastCall.Value).TotalMinutes;
                var remaining = Math.Max(MinimumEstimateMinutes, (int)Math.Ceiling(medianMinutes - elapsedMinutes));
                return remaining;
            }

            return MinimumEstimateMinutes;
        }

        // Caso geral: pessoas à frente × mediana do intervalo
        return (int?)Math.Ceiling(peopleAhead * medianMinutes);
    }

    /// <summary>
    /// Constrói a lista de intervalos válidos entre chamadas consecutivas.
    /// </summary>
    /// <param name="completed">Tickets Completed (ordenados ou não).</param>
    /// <param name="now">Momento atual (UTC).</param>
    /// <returns>Lista de intervalos em minutos (double) que respeitam o limiar de inatividade.</returns>
    private static List<double> BuildValidIntervals(IEnumerable<Ticket> completed, DateTime now)
    {
        // Ordena por CalledAt crescente (mais antigo → mais recente)
        var ordered = completed
            .Where(t => t.CalledAt.HasValue)
            .OrderBy(t => t.CalledAt)
            .ToList();

        var intervals = new List<double>();

        for (int i = 1; i < ordered.Count; i++)
        {
            var previousCall = ordered[i - 1].CalledAt!.Value;
            var currentCall = ordered[i].CalledAt!.Value;

            var diffMinutes = (currentCall - previousCall).TotalMinutes;

            // Descarta intervalos excessivos (períodos de inatividade)
            if (diffMinutes > InactivityThresholdMinutes)
            {
                continue;
            }

            intervals.Add(diffMinutes);
        }

        // Mantém apenas os últimos WindowSize intervalos
        return intervals.TakeLast(WindowSize).ToList();
    }

    /// <summary>
    /// Calcula a mediana de uma lista de valores.
    /// </summary>
    /// <param name="values">Lista de valores.</param>
    /// <returns>Mediana dos valores.</returns>
    /// <exception cref="ArgumentException">Lançada quando a lista é vazia.</exception>
    private static double Median(IReadOnlyList<double> values)
    {
        if (values.Count == 0)
        {
            throw new ArgumentException("Lista vazia não possui mediana.", nameof(values));
        }

        var sorted = values.OrderBy(v => v).ToList();
        var mid = sorted.Count / 2;

        if (sorted.Count % 2 == 1)
        {
            return sorted[mid];
        }

        return (sorted[mid - 1] + sorted[mid]) / 2.0;
    }
}
