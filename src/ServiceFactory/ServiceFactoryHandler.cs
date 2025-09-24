using DataAccess;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services;
using Services.Interfaces;
using Services.Mapping;

namespace ServiceFactory;

public static class ServiceFactoryHandler
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        // ASP.NET
        services.AddHttpContextAccessor();

        // DataAccess
        services.AddDbContext<SqlContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IRepository<User>, UserRepository>();
        services.AddScoped<IRepository<Event>, EventRepository>();
        services.AddScoped<IRepository<Role>, RoleRepository>();
        services.AddScoped<IRepository<Domain.Attraction>, AttractionRepository>();
        services.AddScoped<IRepository<Domain.Incident>, IncidentRepository>();
        services.AddScoped<IRepository<Ticket>, TicketRepository>();
        services.AddScoped<IRepository<Visit>, VisitRepository>();

        // Services
        services.AddAutoMapper(cfg => { }, typeof(UserProfile).Assembly);
        services.AddSingleton<ITimeService, TimeService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IEventService, EventService>();

        services.AddScoped<IAttractionService, AttractionService>();
        services.AddScoped<IAccessService, AccessService>();
        services.AddScoped<IIncidentService, IncidentService>();
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}
