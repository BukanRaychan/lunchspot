using LunchSpot.Application.MappingProfiles;
using LunchSpot.Application.Services;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LunchSpot.Application;

public static class ApplicationServiceExtensions
{
  public static void AddApplicationServices(this IServiceCollection services)
  {
    services.AddAutoMapper(_ => { }, typeof(ApplicationServiceExtensions).Assembly);
    services.AddAutoMapper(typeof(CameraSettingProfile));
    services.AddAutoMapper(typeof(CanteenProfile));
    services.AddAutoMapper(typeof(CanteenTableProfile));
    services.AddAutoMapper(typeof(OccupancySettingProfile));
    services.AddAutoMapper(typeof(PointProfile));
    services.AddAutoMapper(typeof(StatusProfile));
    services.AddAutoMapper(typeof(YoloSettingProfile));

    services.AddScoped<ICanteenService, CanteenService>();
    services.AddScoped<ICanteenTableService, CanteenTableService>();
    services.AddScoped<ICameraSettingService, CameraSettingService>();
    services.AddScoped<IStatusService, StatusService>();
    services.AddScoped<IYoloSettingService, YoloSettingService>();
    services.AddScoped<IOccupancySettingService, OccupancySettingService>();
  }
}
