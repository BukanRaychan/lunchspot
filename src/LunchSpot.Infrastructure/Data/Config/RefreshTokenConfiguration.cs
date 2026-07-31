using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
  public void Configure(EntityTypeBuilder<RefreshToken> builder)
  {
    builder.HasKey(rt => rt.Id);

    builder.Property(rt => rt.Token)
        .HasMaxLength(200)
        .IsRequired();

    builder.HasIndex(rt => rt.Token)
        .IsUnique();

    builder.Property(rt => rt.UserId)
        .IsRequired();

    builder.Property(rt => rt.CreatedAt).IsRequired();

    builder.Property(rt => rt.ExpiresAt).IsRequired();

    builder.HasOne<ApplicationUser>()
        .WithMany()
        .HasForeignKey(rt => rt.UserId)
        .OnDelete(DeleteBehavior.Cascade);
  }
}
