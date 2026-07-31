using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Repositories;

public class CameraSettingRepository(AppDbContext dbContext) : ICameraSettingRepository
{
  public async Task<List<CameraSetting>> GetAllAsync()
  {
    return await dbContext.CameraSettings.ToListAsync();
  }

  public async Task<PagedResponseDto<CameraSetting>> GetPagedAsync(PaginationQueryDto paginationQuery)
  {
    int totalRecords = await dbContext.CameraSettings.CountAsync();

    List<CameraSetting> data = await dbContext.CameraSettings
        .Skip((paginationQuery.PageNumber - 1) * paginationQuery.PageSize)
        .Take(paginationQuery.PageSize)
        .ToListAsync();

    return PagedResponseDto<CameraSetting>.Create(data, paginationQuery.PageNumber, paginationQuery.PageSize, totalRecords);
  }

  public async Task<CameraSetting?> GetById(Guid id)
  {
    return await dbContext.CameraSettings.FindAsync(id);
  }

  public async Task<CameraSetting?> GetByCanteenId(Guid canteenId)
  {
    CameraSetting? data = await dbContext.CameraSettings
        .Where(c => c.CanteenId == canteenId)
        .FirstOrDefaultAsync();

    return data;
  }

  public async Task<CameraSetting> CreateAsync(CameraSetting camera)
  {
    dbContext.CameraSettings.Add(camera);
    await dbContext.SaveChangesAsync();
    return camera;
  }

  public async Task<CameraSetting?> UpdateAsync(Guid id, CameraSetting camera)
  {
    CameraSetting? existing = await dbContext.CameraSettings.FindAsync(id);
    if (existing is null)
    {
      return null;
    }

    camera.Id = id;
    dbContext.Entry(existing).CurrentValues.SetValues(camera);
    await dbContext.SaveChangesAsync();
    return existing;
  }

  public async Task DeleteAsync(Guid id)
  {
    CameraSetting? camera = await dbContext.CameraSettings.FindAsync(id);
    if (camera is not null)
    {
      dbContext.CameraSettings.Remove(camera);
      await dbContext.SaveChangesAsync();
    }
  }

  public async Task<bool> IsExist(Guid id)
  {
    return await dbContext.CameraSettings.AnyAsync(c => c.Id == id);
  }
}
