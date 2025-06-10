using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Infrastructure.Data.Configurations;

public class UserMatchConfiguration : IEntityTypeConfiguration<UserMatch>
{
    public void Configure(EntityTypeBuilder<UserMatch> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.InitiatorId)
            .IsRequired();

        builder.Property(m => m.TargetId)
            .IsRequired();

        builder.Property(m => m.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.Property(m => m.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(m => new { m.InitiatorId, m.TargetId })
            .IsUnique()
            .HasDatabaseName("IX_UserMatches_InitiatorId_TargetId");

        builder.HasIndex(m => m.Status)
            .HasDatabaseName("IX_UserMatches_Status");

        // Relationships
        builder.HasOne(m => m.Initiator)
            .WithMany(u => u.InitiatedMatches)
            .HasForeignKey(m => m.InitiatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Target)
            .WithMany(u => u.ReceivedMatches)
            .HasForeignKey(m => m.TargetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
