using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class CameraSettingConfiguration : IEntityTypeConfiguration<CameraSetting>
{
  public void Configure(EntityTypeBuilder<CameraSetting> builder)
  {
    builder.HasKey(c => c.Id);

    builder.HasIndex(c => c.CanteenId).IsUnique();

    builder.HasOne(c => c.Canteen)
      .WithOne()            
      .HasForeignKey<CameraSetting>(c => c.CanteenId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.Property(c => c.DeviceName).IsRequired();

    builder.Property(c => c.DevicePath).IsRequired();

    builder.Property(c => c.DelayedIntervalSeconds).IsRequired();

    builder.Property(c => c.IsActive).IsRequired();

    builder.Property(c => c.CreatedAt).IsRequired();

    builder.ToTable(t => t.HasCheckConstraint("CK_CameraSettings_DelayedIntervalSeconds", "DelayedIntervalSeconds > 0"));
  }
}
