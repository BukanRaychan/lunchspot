using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class PointConfiguration : IEntityTypeConfiguration<Point>
{
  public void Configure(EntityTypeBuilder<Point> builder)
  {
    builder.HasKey(p => p.Id);

    builder.Property(p => p.X).IsRequired();

    builder.Property(p => p.Y).IsRequired();

    builder.Property(p => p.CanteenTableId).IsRequired();
  }
}
