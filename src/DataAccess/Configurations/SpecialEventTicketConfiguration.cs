using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class SpecialEventTicketConfiguration : IEntityTypeConfiguration<SpecialEventTicket>
{
    public void Configure(EntityTypeBuilder<SpecialEventTicket> builder)
    {
        builder
            .Navigation(se => se.Event)
            .AutoInclude();
    }
}
