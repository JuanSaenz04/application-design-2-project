using System.Reflection;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class SqlContext(DbContextOptions<SqlContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Attraction> Attractions { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Incident> Incidences { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Visit> Visits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.TicketId);

            entity.HasDiscriminator<string>("TicketType")
                .HasValue<Ticket>("Base")
                .HasValue<SpecialEventTicket>("SpecialEvent");
        });

        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasKey(v => v.UserId);

            entity.HasOne(v => v.TicketUsed)
                .WithMany()
                .HasForeignKey("TicketId");
        });
    }
}
