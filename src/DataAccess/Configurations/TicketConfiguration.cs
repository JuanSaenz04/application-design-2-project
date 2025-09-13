using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.TicketId);

        builder.HasDiscriminator<string>("TicketType")
            .HasValue<Ticket>("Base")
            .HasValue<SpecialEventTicket>("SpecialEvent");

        builder
            .HasOne(t => t.Owner)
            .WithMany()
            .HasForeignKey(t => t.OwnerId);
    }
}
