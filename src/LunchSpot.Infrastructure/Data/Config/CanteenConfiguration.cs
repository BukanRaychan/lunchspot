using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class CanteenConfiguration : IEntityTypeConfiguration<Canteen>
{
  public void Configure(EntityTypeBuilder<Canteen> builder)
  {
    builder.HasKey(c => c.Id);

    builder.Property(c => c.Name)
        .HasMaxLength(DataSchemaConstants.DEFAULT_NAME_LENGTH)
        .IsRequired();

    builder.Property(c => c.CreatedAt).IsRequired();

    builder.Property(c => c.UpdatedAt).IsRequired();

    builder.HasMany(c => c.CanteenTables)
        .WithOne(t => t.Canteen)
        .HasForeignKey(t => t.CanteenId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(c => c.CameraSetting)
        .WithOne(cc => cc.Canteen)
        .HasForeignKey<CameraSetting>(cc => cc.CanteenId)
        .OnDelete(DeleteBehavior.Cascade);
  }
}
