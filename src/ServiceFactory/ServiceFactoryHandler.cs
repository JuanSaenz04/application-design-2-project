using DataAccess;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using DataAccess.Stores;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services;
using Services.Interfaces;
using Services.Mapping;
using Services.RankingStrategies;

namespace ServiceFactory;

public static class ServiceFactoryHandler
{
    public static readonly string AllowSpecificOrigins = "_allowSpecificOrigins";

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(name: AllowSpecificOrigins,
                policy =>
                {
                    var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                                         ?? ["http://localhost:4200"];

                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
        });

        // ASP.NET
        services.AddHttpContextAccessor();

        // DataAccess
        services.AddDbContext<SqlContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IRepository<User>, UserRepository>();
        services.AddScoped<IRepository<Event>, EventRepository>();
        services.AddScoped<IRepository<Role>, RoleRepository>();
        services.AddScoped<IRepository<Attraction>, AttractionRepository>();
        services.AddScoped<IRepository<Incident>, IncidentRepository>();
        services.AddScoped<IRepository<Ticket>, TicketRepository>();
        services.AddScoped<IRepository<Visit>, VisitRepository>();
        services.AddScoped<IRepository<Score>, ScoreRepository>();
        services.AddScoped<IRepository<Reward>, RewardRepository>();
        services.AddScoped<IRepository<PointTransaction>, PointTransactionRepository>();
        services.AddScoped<IRepository<Maintenance>, MaintenanceRepository>();
        services.AddScoped<IAppSettingStore, AppSettingStore>();

        // Strategies
        services.AddSingleton<IRankingStrategy, PointsPerAttractionStrategy>();
        services.AddSingleton<IRankingStrategy, PointsPerSpecialEventStrategy>();
        services.AddSingleton<IRankingStrategy, PointsPerComboStrategy>();

        // Providers and registries
        services.AddSingleton<IRankingStrategyRegistry, DynamicRankingStrategyRegistry>();
        services.AddScoped<IRankingStrategyProvider, RankingStrategyProvider>();

        // Services
        services.AddAutoMapper(cfg => { }, typeof(UserProfile).Assembly);
        services.AddScoped<ITimeService, TimeService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IEventService, EventService>();

        services.AddScoped<IAttractionService, AttractionService>();
        services.AddScoped<IAccessService, AccessService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IIncidentService, IncidentService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRankingService, RankingService>();
        services.AddScoped<IRewardService, RewardService>();
        services.AddScoped<IPointTransactionService, PointTransactionService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();

        return services;
    }
}
