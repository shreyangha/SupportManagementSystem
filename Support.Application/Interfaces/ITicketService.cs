using Support.Application.DTOs;

namespace Support.Application.Interfaces;

public interface ITicketService
{
    Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request);
}
