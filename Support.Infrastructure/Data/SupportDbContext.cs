using Microsoft.EntityFrameworkCore;
using Support.Domain.Entities;

namespace Support.Infrastructure.Data;

public class SupportDbContext : DbContext
{
    public SupportDbContext(DbContextOptions<SupportDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
}
