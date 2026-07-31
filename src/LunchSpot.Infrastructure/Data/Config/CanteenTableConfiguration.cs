using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class CanteenTableConfiguration : IEntityTypeConfiguration<CanteenTable>
{
  public void Configure(EntityTypeBuilder<CanteenTable> builder)
  {

    builder.HasKey(t => t.Id);

    builder.Property(t => t.CanteenId).IsRequired();

    builder.Property(c => c.Name)
        .HasMaxLength(DataSchemaConstants.DEFAULT_NAME_LENGTH)
        .IsRequired();

    builder.Property(t => t.NSidedPolygon).IsRequired();

    builder.Property(t => t.ContainerAreaWidth).IsRequired();

    builder.Property(t => t.ContainerAreaHeight).IsRequired();

    builder.Property(t => t.UpdatedAt).IsRequired();

    builder.HasOne(t => t.Status)
        .WithMany(s => s.CanteenTables)
        .HasForeignKey(t => t.StatusId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.HasMany(t => t.Points)
        .WithOne(p => p.CanteenTable)
        .HasForeignKey(p => p.CanteenTableId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Cascade);
  }
}
