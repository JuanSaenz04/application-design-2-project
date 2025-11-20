using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class MaintenanceConfiguration : IEntityTypeConfiguration<Maintenance>
{
    public void Configure(EntityTypeBuilder<Maintenance> builder)
    {
        builder
            .HasOne(m => m.Attraction)
            .WithMany()
            .HasForeignKey(m => m.AttractionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(m => m.Incident)
            .WithMany(i => i.Maintenances)
            .HasForeignKey(m => m.IncidentId)
            .OnDelete(DeleteBehavior.ClientCascade);
    }
}
