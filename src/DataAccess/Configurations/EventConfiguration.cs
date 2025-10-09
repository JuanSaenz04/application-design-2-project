using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder
            .HasMany(e => e.Attractions)
            .WithMany()
            .UsingEntity(
                "EventAttraction",
                r => r
                    .HasOne(typeof(Attraction))
                    .WithMany()
                    .HasForeignKey("AttractionId")
                    .OnDelete(DeleteBehavior.Cascade),
                l => l
                    .HasOne(typeof(Event))
                    .WithMany()
                    .HasForeignKey("EventId")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("EventId", "AttractionId");
                });

        builder
            .Navigation(e => e.Attractions)
            .AutoInclude();
    }
}
