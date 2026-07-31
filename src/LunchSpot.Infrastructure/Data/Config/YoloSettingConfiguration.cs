using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class YoloSettingConfiguration : IEntityTypeConfiguration<YoloSetting>
{
  public void Configure(EntityTypeBuilder<YoloSetting> builder)
  {
    builder.HasKey(c => c.Id);

    builder.Property(c => c.ConfidenceThreshold).IsRequired();

    builder.Property(c => c.IouThreshold).IsRequired();

    builder.ToTable(t =>
    {
      t.HasCheckConstraint("CK_YoloSettings_ConfidenceThreshold", "ConfidenceThreshold > 0 AND ConfidenceThreshold < 1");
      t.HasCheckConstraint("CK_YoloSettings_IouThreshold", "IouThreshold > 0 AND IouThreshold < 1");
    });
  }
}
