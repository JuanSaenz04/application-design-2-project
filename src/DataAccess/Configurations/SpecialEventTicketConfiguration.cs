using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class SpecialEventTicketConfiguration : IEntityTypeConfiguration<SpecialEventTicket>
{
    public void Configure(EntityTypeBuilder<SpecialEventTicket> builder)
    {
        builder
            .HasMany(t => t.IncludedAttractions)
            .WithMany();

        builder
            .Navigation(t => t.IncludedAttractions)
            .HasField("_includedAttractions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasKey(t => t.TicketId);
    }
}
