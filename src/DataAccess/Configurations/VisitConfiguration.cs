using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class VisitConfiguration : IEntityTypeConfiguration<Visit>
{
    public void Configure(EntityTypeBuilder<Visit> builder)
    {
        builder.HasKey(v => v.VisitId);

        builder
            .HasOne(v => v.TicketUsed)
            .WithMany()
            .HasForeignKey(v => v.TicketId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a ticket if it's referenced by a visit

        builder
            .HasOne(v => v.Visitor)
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade); // Deleting a user deletes their visits
        builder
            .HasOne(v => v.AttractionVisited)
            .WithMany(a => a.Visits)
            .HasForeignKey("AttractionId")
            .OnDelete(DeleteBehavior.Cascade); // Deleting an attraction deletes its visits
    }
}
