using System.Reflection;
using LunchSpot.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
  public DbSet<Canteen> Canteens => Set<Canteen>();
  public DbSet<CameraSetting> CameraSettings => Set<CameraSetting>();
  public DbSet<CanteenTable> CanteenTables => Set<CanteenTable>();
  public DbSet<Point> Points => Set<Point>();
  public DbSet<Status> Statuses => Set<Status>();
  public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
  public DbSet<OccupancySetting> OccupancySettings => Set<OccupancySetting>();
  public DbSet<YoloSetting> YoloSettings => Set<YoloSetting>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }

}
