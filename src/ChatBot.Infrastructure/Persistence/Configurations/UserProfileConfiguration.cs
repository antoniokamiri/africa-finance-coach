using ChatBot.Domain.Profiles;
using ChatBot.Infrastructure.Identity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatBot.Infrastructure.Persistence.Configurations;

/// <summary>How <see cref="UserProfile"/> maps to the database table.</summary>
internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("UserProfiles");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.UserId).IsRequired().HasMaxLength(450);
        builder.HasIndex(p => p.UserId).IsUnique(); // one profile per user

        // Deleting the account (Identity "Delete personal data") deletes the profile too.
        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<UserProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Store the enum as readable text ("Starter") rather than a number.
        builder.Property(p => p.ExperienceLevel).HasConversion<string>().HasMaxLength(20);
    }
}
