using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Studdy.Domain.Features.Users;

namespace Studdy.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Bio)
            .HasMaxLength(1000);

        builder.Property(u => u.StudyField)
            .HasMaxLength(100);

        builder.Property(u => u.University)
            .HasMaxLength(200);

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");

        builder.HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName("IX_Users_Username");

        // Relationships
        builder.HasMany(u => u.InitiatedMatches)
            .WithOne(m => m.Initiator)
            .HasForeignKey(m => m.InitiatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.ReceivedMatches)
            .WithOne(m => m.Target)
            .HasForeignKey(m => m.TargetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
