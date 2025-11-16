using System.Reflection;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Attraction> Attractions { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Incident> Incidents { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Visit> Visits { get; set; }
    public DbSet<Score> Scores { get; set; }
    public DbSet<AppSetting> AppSettings { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Reward> Rewards { get; set; }
    public DbSet<PointTransaction> PointTransactions { get; set; }
    public DbSet<Maintenance> Maintenances { get; set; }

    public SqlContext(DbContextOptions<SqlContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
