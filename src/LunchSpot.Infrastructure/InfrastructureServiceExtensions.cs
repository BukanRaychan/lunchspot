using Ardalis.GuardClauses;
using Ardalis.SharedKernel;
using LunchSpot.Core.Detection;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using LunchSpot.Application.Services.Authentication;
using LunchSpot.Core.Auth;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Identity;
using LunchSpot.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LunchSpot.Infrastructure;

public static class InfrastructureServiceExtensions
{
  public static void AddInfrastructureServices(
    this IServiceCollection services,
    ConfigurationManager config,
    ILogger logger)
  {
    string databaseProvider = config["DatabaseProvider"] ?? "Sqlite";

    services.AddDbContext<AppDbContext>(options =>
    {
      switch (databaseProvider)
      {
        case "Postgres":
          string? postgresConnectionString = config.GetConnectionString("PostgresConnection");
          Guard.Against.Null(postgresConnectionString);
          options.UseNpgsql(postgresConnectionString);
          break;
        default:
          string? sqliteConnectionString = config.GetConnectionString("SqliteConnection");
          Guard.Against.Null(sqliteConnectionString);
          options.UseSqlite(sqliteConnectionString);
          options.AddInterceptors(new SqlitePragmaInterceptor());
          break;
      }
    });

    services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
    services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
    services.AddSingleton<ICameraDeviceEnumerator, DirectShowCameraDeviceEnumerator>();
    services.AddScoped<ICameraDeviceProvider, DirectShowCameraDeviceProvider>();
    services.AddScoped<ICanteenRepository, CanteenRepository>();
    services.AddScoped<ICanteenTableRepository, CanteenTableRepository>();
    services.AddScoped<ICameraSettingRepository, CameraSettingRepository>();
    services.AddScoped<IStatusRepository, StatusRepository>();
    services.AddScoped<IOccupancySettingRepository, OccupancySettingRepository>();
    services.AddScoped<IYoloSettingRepository, YoloSettingRepository>();
    services.AddSingleton<IYoloSettingCache, YoloSettingCache>();
    services.AddSingleton<ICameraDetectionIntervalCache, CameraDetectionIntervalCache>();

    services.AddIdentityCore<ApplicationUser>()
      .AddEntityFrameworkStores<AppDbContext>();

    services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));
    services.AddScoped<ITokenService, JwtTokenService>();
    services.AddScoped<IAuthService, AuthService>();

    services.AddScoped<IOpenCvCameraService, OpenCvCameraService>();

    services.Configure<DetectionOptions>(config.GetSection(DetectionOptions.SectionName));
    services.AddSingleton<ILatestFrameCache, LatestFrameCache>();
    services.AddScoped<IDetectionService, DetectionService>();
    services.AddSingleton<IObjectDetector, YoloObjectDetector>();
    services.AddTransient<IVideoCaptureDevice, OpenCvVideoCaptureDevice>();
    services.AddTransient<ICameraFrameSource, OpenCvCameraFrameSource>();
    services.AddSingleton<DetectionOrchestrator>();
    services.AddSingleton<IDetectionOrchestrator>(sp => sp.GetRequiredService<DetectionOrchestrator>());
    services.AddHostedService(sp => sp.GetRequiredService<DetectionOrchestrator>());
    services.AddSingleton<ITableOccupancyService, TableOccupancyService>();
    services.AddSingleton<ITableStateTracker, TableStateTracker>();

    logger.LogInformation("{Project} services registered", "Infrastructure");
  }
}
