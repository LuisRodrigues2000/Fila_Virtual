namespace FilaVirtual.Application.Services;

using FilaVirtual.Application.DTOs.Requests;
using FilaVirtual.Application.DTOs.Responses;
using FilaVirtual.Application.Interfaces;
using FilaVirtual.Domain.Entities;
using FilaVirtual.Domain.Exceptions;
using FilaVirtual.Domain.ValueObjects;

/// <summary>
/// Orquestra os casos de uso da fila virtual, validando regras e coordenando persistência.
/// </summary>
public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;
    private readonly IWaitTimeEstimator _waitTimeEstimator;

    /// <summary>
    /// Inicializa uma nova instância do serviço.
    /// </summary>
    /// <param name="repository">Repositório de tickets.</param>
    /// <param name="waitTimeEstimator">Estimador de tempo de espera.</param>
    public TicketService(ITicketRepository repository, IWaitTimeEstimator waitTimeEstimator)
    {
        _repository = repository;
        _waitTimeEstimator = waitTimeEstimator;
    }

    /// <inheritdoc/>
    public async Task<TicketResponse> JoinQueueAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        // Valida o CPF (lança InvalidCpfException se inválido)
        var cpf = new Cpf(request.Cpf);

        // Verifica se já existe participação ativa para o CPF
        var existingTicket = await _repository.GetActiveByCpfAsync(cpf.Value, cancellationToken);
        if (existingTicket is not null)
        {
            throw new DuplicateActiveTicketException(cpf.Value);
        }

        // Calcula o próximo número sequencial
        var maxSequence = await _repository.GetMaxSequenceNumberAsync(cancellationToken);
        var nextSequence = maxSequence + 1;

        // Cria o ticket
        var ticket = new Ticket(request.CustomerName, cpf, (int)nextSequence);

        // Persiste
        await _repository.AddAsync(ticket, cancellationToken);

        // Retorna DTO
        return MapToResponse(ticket);
    }

    /// <inheritdoc/>
    public async Task<TicketResponse?> GetTicketByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var ticket = await _repository.GetByTokenAsync(token, cancellationToken);
        return ticket is null ? null : MapToResponse(ticket);
    }

    /// <inheritdoc/>
    public async Task<QueuePositionResponse?> GetQueuePositionAsync(string token, CancellationToken cancellationToken = default)
    {
        var ticket = await _repository.GetByTokenAsync(token, cancellationToken);

        if (ticket is null || ticket.Status != Domain.Enums.TicketStatus.Waiting)
        {
            return null;
        }

        // Obtém a fila de espera ordenada
        var waitingQueue = await _repository.GetWaitingAsync(cancellationToken);
        var queueList = waitingQueue.ToList();

        // Calcula a posição (índice + 1)
        var position = queueList.FindIndex(t => t.Id == ticket.Id) + 1;
        var peopleAhead = position - 1;

        // Estima o tempo de espera
        var estimatedWaitTime = await _waitTimeEstimator.EstimateAsync(peopleAhead, cancellationToken);

        return new QueuePositionResponse
        {
            SequenceNumber = ticket.SequenceNumber,
            Position = position,
            PeopleAhead = peopleAhead,
            EstimatedWaitTimeMinutes = estimatedWaitTime,
            Status = ticket.Status.ToString(),
            EnteredAtUtc = ticket.CreatedAt
        };
    }

    /// <inheritdoc/>
    public async Task<TicketResponse?> CallNextAsync(CancellationToken cancellationToken = default)
    {
        var waitingQueue = await _repository.GetWaitingAsync(cancellationToken);
        var nextTicket = waitingQueue.FirstOrDefault();

        if (nextTicket is null)
        {
            return null;
        }

        // Chama o próximo (transição Waiting → Completed)
        nextTicket.CallAndComplete();

        // Persiste a atualização
        await _repository.UpdateAsync(nextTicket, cancellationToken);

        return MapToResponse(nextTicket);
    }

    /// <inheritdoc/>
    public async Task CancelTicketAsync(string token, CancellationToken cancellationToken = default)
    {
        var ticket = await _repository.GetByTokenAsync(token, cancellationToken);

        if (ticket is null)
        {
            throw new TicketNotFoundException(token);
        }

        // Cancela (transição Waiting → Cancelled)
        ticket.CancelByCustomer();

        // Persiste a atualização
        await _repository.UpdateAsync(ticket, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TicketResponse>> GetQueueAsync(CancellationToken cancellationToken = default)
    {
        var waitingQueue = await _repository.GetWaitingAsync(cancellationToken);
        return waitingQueue.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Mapeia uma entidade Ticket para o DTO de resposta.
    /// </summary>
    /// <param name="ticket">Entidade a ser mapeada.</param>
    /// <returns>DTO de resposta.</returns>
    private static TicketResponse MapToResponse(Ticket ticket)
    {
        return new TicketResponse
        {
            Id = ticket.Id,
            SequenceNumber = ticket.SequenceNumber,
            CustomerName = ticket.Name,
            MaskedCpf = ticket.Cpf.Mask(),
            Token = ticket.Token.Value,
            Status = ticket.Status.ToString(),
            EnteredAtUtc = ticket.CreatedAt,
            CalledAtUtc = ticket.CalledAt,
            CompletedAtUtc = ticket.CompletedAt,
            CancelledAtUtc = ticket.CancelledAt
        };
    }
}
