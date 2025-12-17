using Support.Domain.Enums;

namespace Support.Application.DTOs;

public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public Guid CreatedBy { get; set; }
}
