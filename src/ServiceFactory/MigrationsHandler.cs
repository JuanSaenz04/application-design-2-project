using DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ServiceFactory;

public static class MigrationsHandler
{
    public static void ApplyMigrations(IServiceProvider services)
    {
        try
        {
            var context = services.GetRequiredService<SqlContext>();
            context.Database.Migrate();
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<SqlContext>>();
            logger.LogError(ex, "An error occurred while applying migrations.");
        }
    }
}
