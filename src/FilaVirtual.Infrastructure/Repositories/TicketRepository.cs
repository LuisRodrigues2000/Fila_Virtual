namespace FilaVirtual.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using FilaVirtual.Application.Interfaces;
using FilaVirtual.Domain.Entities;
using FilaVirtual.Domain.ValueObjects;
using FilaVirtual.Infrastructure.Data;

/// <summary>
/// Implementação do repositório de tickets utilizando Entity Framework Core.
/// </summary>
public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Inicializa uma nova instância do repositório.
    /// </summary>
    /// <param name="context">Contexto do banco de dados.</param>
    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _context.Tickets.AddAsync(ticket, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Ticket?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var tokenValueObject = new Token(token);
        return await _context.Tickets
            .FirstOrDefaultAsync(t => t.Token == tokenValueObject, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Ticket?> GetActiveByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var cpfValueObject = new Cpf(cpf);
        return await _context.Tickets
            .Where(t => t.Cpf == cpfValueObject && t.Status == Domain.Enums.TicketStatus.Waiting)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Ticket>> GetWaitingAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .Where(t => t.Status == Domain.Enums.TicketStatus.Waiting)
            .OrderBy(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Ticket>> GetRecentCompletedAsync(int limit, CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .Where(t => t.Status == Domain.Enums.TicketStatus.Completed && t.CalledAt != null)
            .OrderByDescending(t => t.CalledAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<long> GetMaxSequenceNumberAsync(CancellationToken cancellationToken = default)
    {
        var max = await _context.Tickets
            .MaxAsync(t => (long?)t.SequenceNumber, cancellationToken);
        return max ?? 0;
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
