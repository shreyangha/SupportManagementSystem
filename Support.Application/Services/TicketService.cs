using Support.Application.DTOs;
using Support.Application.Interfaces;
using Support.Domain.Entities;

namespace Support.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request)
    {
        var ticket = new Ticket(
            request.Title,
            request.Description,
            request.Severity,
            request.CreatedBy
        );

        await _ticketRepository.AddAsync(ticket);

        return new TicketResponse
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Severity = ticket.Severity,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt
        };
    }
}
