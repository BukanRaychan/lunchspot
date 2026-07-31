using LunchSpot.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LunchSpot.Infrastructure.Data.Config;

public class StatusConfiguration : IEntityTypeConfiguration<Status>
{
  public void Configure(EntityTypeBuilder<Status> builder)
  {
    builder.HasKey(s => s.Id);
    builder.Property(s => s.Name)
        .HasMaxLength(DataSchemaConstants.DEFAULT_NAME_LENGTH)
        .IsRequired();

    builder.HasData(
        new Status { Id = 1, Name = "Available" },
        new Status { Id = 2, Name = "Occupied" },
        new Status { Id = 3, Name = "Unknown" });
  }
}
