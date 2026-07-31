using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Repositories;

public class CanteenTableRepository(AppDbContext dbContext) : ICanteenTableRepository
{
  public async Task<List<CanteenTable>> GetAllAsync()
  {
    return await dbContext.CanteenTables
        .Include(t => t.Points)
        .Include(t => t.Status)
        .ToListAsync();
  }

  public async Task<PagedResponseDto<CanteenTable>> GetPagedAsync(PaginationQueryDto paginationQuery)
  {
    int totalRecords = await dbContext.CanteenTables.CountAsync();

    List<CanteenTable> items = await dbContext.CanteenTables
        .Include(t => t.Points)
        .Include(t => t.Status)
        .Skip((paginationQuery.PageNumber - 1) * paginationQuery.PageSize)
        .Take(paginationQuery.PageSize)
        .ToListAsync();

    PagedResponseDto<CanteenTable> result = PagedResponseDto<CanteenTable>.Create(items, paginationQuery.PageNumber, paginationQuery.PageSize, totalRecords);
    return result;
  }

  public async Task<CanteenTable?> GetById(Guid id)
  {
    return await dbContext.CanteenTables
        .Include(t => t.Points)
        .Include(t => t.Status)
        .FirstOrDefaultAsync(t => t.Id == id);
  }

  public async Task<PagedResponseDto<CanteenTable>> GetByCanteenId(Guid canteenId)
  {
    int totalRecords = await dbContext.CanteenTables.CountAsync(t => t.CanteenId == canteenId);

    List<CanteenTable> items = await dbContext.CanteenTables
        .Include(t => t.Points)
        .Include(t => t.Status)
        .Where(t => t.CanteenId == canteenId)
        .ToListAsync();

    PagedResponseDto<CanteenTable> result = PagedResponseDto<CanteenTable>.Create(items, 1, totalRecords == 0 ? 10 : totalRecords, totalRecords);
    return result;
  }

  public async Task<List<CanteenTable>> GetListByCanteenIdAsync(Guid canteenId)
  {
    return await dbContext.CanteenTables
        .Include(t => t.Points)
        .Where(t => t.CanteenId == canteenId)
        .ToListAsync();
  }

  public async Task<CanteenTable> CreateAsync(CanteenTable canteenTable)
  {
    dbContext.CanteenTables.Add(canteenTable);
    await dbContext.SaveChangesAsync();
    return canteenTable;
  }

  public async Task<CanteenTable?> UpdateAsync(Guid id, CanteenTable canteenTable)
  {
    CanteenTable? existing = await GetById(id);
    if (existing is null)
    {
      return null;
    }
    canteenTable.Id = id;
    dbContext.Entry(existing).CurrentValues.SetValues(canteenTable);

    await dbContext.SaveChangesAsync();
    return existing;
  }

  public async Task DeleteAsync(Guid id)
  {
    CanteenTable? canteenTable = await dbContext.CanteenTables.FindAsync(id);
    if (canteenTable is not null)
    {
      dbContext.CanteenTables.Remove(canteenTable);
      await dbContext.SaveChangesAsync();
    }
  }

  public async Task<bool> IsExist(Guid id)
  {
    return await dbContext.CanteenTables.AnyAsync(t => t.Id == id);
  }

  public async Task<bool> UpdateStatusTableAsync(UpdateCanteenTableStatusDto dto)
  {
    int updatedRows = await dbContext.CanteenTables
      .Where(t => t.Id == dto.Id)
      .ExecuteUpdateAsync(s => s.SetProperty(t => t.StatusId, dto.StatusId));
      
    bool isUpdated = updatedRows > 0;
      
    return isUpdated;
  }
}
