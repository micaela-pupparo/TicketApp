using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TicketApp.Core.Application.Abstractions.Repositories;
using TicketApp.Core.Application.Comments;
using TicketApp.Core.Application.Services;
using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Persistence;
using TicketApp.Core.Persistence.Repositories;

namespace TicketApp.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddTicketPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TicketAppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.EnableRetryOnFailure()));

        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketCommentRepository, TicketCommentRepository>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ITicketCommentService, TicketCommentService>();

        return services;
    }
}
