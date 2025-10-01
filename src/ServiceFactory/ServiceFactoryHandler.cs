using System.Reflection;
using System.Text;
using DataAccess;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using DataAccess.Stores;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Services;
using Services.Interfaces;
using Services.Mapping;
using Services.RankingStrategies;

namespace ServiceFactory;

public static class ServiceFactoryHandler
{
    public static readonly string AllowSpecificOrigins = "_allowSpecificOrigins";

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration, Assembly apiAssembly)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(name: AllowSpecificOrigins,
                policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
        });
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            var xmlFile = $"{apiAssembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            options.IncludeXmlComments(xmlPath);

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.OperationFilter<SecurityRequirementsOperationFilter>();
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

        services.AddAuthentication()
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                };
            });

        return services;
    }
}
