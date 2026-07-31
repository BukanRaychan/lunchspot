using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Repositories;

public class CanteenRepository(AppDbContext dbContext) : ICanteenRepository
{
  public async Task<List<Canteen>> GetAllAsync()
  {
    return await dbContext.Canteens.ToListAsync();
  }

  public async Task<PagedResponseDto<Canteen>> GetPagedAsync(PaginationQueryDto paginationQuery)
  {
    int totalRecords = await dbContext.Canteens.CountAsync();

    List<Canteen> items = await dbContext.Canteens
        .Skip((paginationQuery.PageNumber - 1) * paginationQuery.PageSize)
        .Take(paginationQuery.PageSize)
        .ToListAsync();

    PagedResponseDto<Canteen> result = PagedResponseDto<Canteen>.Create(items, paginationQuery.PageNumber, paginationQuery.PageSize, totalRecords);
    return result;
  }

  public async Task<Canteen?> GetById(Guid id)
  {
    return await dbContext.Canteens
        .Include(c => c.CanteenTables)
        .ThenInclude(t => t.Status)
        .Include(c => c.CanteenTables)
        .ThenInclude(t => t.Points)
        .Include(c => c.CameraSetting)
        .AsSplitQuery()
        .FirstOrDefaultAsync(c => c.Id == id);
  }

  public async Task<Canteen> CreateAsync(Canteen canteen)
  {
    dbContext.Canteens.Add(canteen);
    await dbContext.SaveChangesAsync();
    return canteen;
  }

  public async Task<Canteen?> UpdateAsync(Guid id, Canteen canteen)
  {
    Canteen? existing = await GetById(id);
    if (existing is null)
    {
      return null;
    }
    canteen.Id = id;
    dbContext.Entry(existing).CurrentValues.SetValues(canteen);
    await dbContext.SaveChangesAsync();
    return existing;
  }

  public async Task DeleteAsync(Guid id)
  {
    Canteen? canteen = await dbContext.Canteens.FindAsync(id);
    if (canteen is not null)
    {
      dbContext.Canteens.Remove(canteen);
      await dbContext.SaveChangesAsync();
    }
  }

  public async Task<bool> IsExist(Guid id)
  {
    return await dbContext.Canteens.AnyAsync(c => c.Id == id);
  }
}
