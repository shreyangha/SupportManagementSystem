using Support.Domain.Enums;

namespace Support.Domain.Entities;

public class Ticket
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public Severity Severity { get; private set; }
    public TicketStatus Status { get; private set; }
    public Guid CreatedBy { get; private set; }
    public Guid? AssignedTo { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    #pragma warning disable CS8618
    private Ticket() { }
    #pragma warning restore CS8618
    

    public Ticket(string title, string description, Severity severity, Guid createdBy)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Severity = severity;
        Status = TicketStatus.Open;
        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;
    }

    public void Assign(Guid agentId)
    {
        AssignedTo = agentId;
        Status = TicketStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Resolve()
    {
        Status = TicketStatus.Resolved;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Close()
    {
        Status = TicketStatus.Closed;
        UpdatedAt = DateTime.UtcNow;
    }
}
