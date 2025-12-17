using Support.Domain.Entities;

namespace Support.Application.Interfaces;

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket);
    Task<Ticket?> GetByIdAsync(Guid id);
}
