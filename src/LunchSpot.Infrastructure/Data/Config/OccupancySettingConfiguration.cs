using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class OccupancySettingConfiguration : IEntityTypeConfiguration<OccupancySetting>
{
  public void Configure(EntityTypeBuilder<OccupancySetting> builder)
  {
    builder.HasKey(c => c.Id);

    builder.Property(c => c.PersonEnterThresholdSeconds).IsRequired();

    builder.Property(c => c.PersonExitThresholdSeconds).IsRequired();

    builder.Property(c => c.MinimumOverlapThreshold).IsRequired();

    builder.Property(c => c.CacheDuration).IsRequired();

    builder.ToTable(t =>
    {
      t.HasCheckConstraint("CK_OccupancySettings_PersonEnterThresholdSeconds", "PersonEnterThresholdSeconds >= 0");
      t.HasCheckConstraint("CK_OccupancySettings_PersonExitThresholdSeconds", "PersonExitThresholdSeconds >= 0");
      t.HasCheckConstraint("CK_OccupancySettings_MinimumOverlapThreshold", "MinimumOverlapThreshold > 0 AND MinimumOverlapThreshold < 1");
    });
  }
}
