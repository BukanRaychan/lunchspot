using LunchSpot.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LunchSpot.Infrastructure.Data;

public static class SeedData
{
  private const string AdminEmail = "admin@lunchspot.local";
  private const string AdminPassword = "Admin123!";

  public static void Initialize(IServiceProvider serviceProvider, bool includeDemoData = true)
  {
    if (includeDemoData)
    {
      using AppDbContext dbContext = new AppDbContext(serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>());
      PopulateTestData(dbContext);
    }

    UserManager<ApplicationUser> userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    SeedAdminUser(userManager).GetAwaiter().GetResult();
  }

  private static void PopulateTestData(AppDbContext dbContext)
  {
    if (dbContext.Canteens.Any())
      return;

    Canteen canteen = new Canteen { Name = "Canteen A" };

    CameraSetting cameraSetting = new CameraSetting
    {
      Canteen = canteen,
      DeviceName = "Camera A",
      DelayedIntervalSeconds = 3,
      IsActive = true
    };

    if (!dbContext.OccupancySettings.Any())
    {
      dbContext.OccupancySettings.Add(new OccupancySetting());
    }

    dbContext.Canteens.Add(canteen);
    dbContext.CameraSettings.Add(cameraSetting);
    dbContext.SaveChanges();
  }

  private static async Task SeedAdminUser(UserManager<ApplicationUser> userManager)
  {
    if (await userManager.FindByEmailAsync(AdminEmail) is not null)
    {
      return;
    }

    ApplicationUser admin = new ApplicationUser
    {
      UserName = AdminEmail,
      Email = AdminEmail,
      EmailConfirmed = true,
      CreatedAt = DateTime.UtcNow
    };

    await userManager.CreateAsync(admin, AdminPassword);
  }
}
