using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property("_salt")
            .HasColumnName("PasswordSalt")
            .IsRequired();

        builder.Property("_hashedPassword")
            .HasColumnName("PasswordHash")
            .IsRequired();
    }
}
