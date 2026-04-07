using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TicketApp.Core.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TicketAppDbContext>
{
    public TicketAppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TicketAppDbContext>();

        var connectionString = Environment.GetEnvironmentVariable("TICKETAPP_CONNECTION_STRING")
            ?? "Server=.\\SQLEXPRESS;Database=TicketAppDb;Trusted_Connection=True;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString);

        return new TicketAppDbContext(optionsBuilder.Options);
    }
}
