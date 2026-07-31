using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface ICanteenRepository
{
  Task<List<Canteen>> GetAllAsync();

  Task<PagedResponseDto<Canteen>> GetPagedAsync(PaginationQueryDto paginationQuery);

  Task<Canteen?> GetById(Guid id);

  Task<Canteen> CreateAsync(Canteen canteen);

  Task<Canteen?> UpdateAsync(Guid id, Canteen canteen);

  Task DeleteAsync(Guid id);

  Task<bool> IsExist(Guid id);
}
