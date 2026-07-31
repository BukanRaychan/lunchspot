using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface ICanteenTableRepository
{
  Task<PagedResponseDto<CanteenTable>> GetPagedAsync(PaginationQueryDto paginationQuery);

  Task<CanteenTable?> GetById(Guid id);

  Task<PagedResponseDto<CanteenTable>> GetByCanteenId(Guid canteenTableId);

  Task<List<CanteenTable>> GetListByCanteenIdAsync(Guid canteenId);

  Task<CanteenTable> CreateAsync(CanteenTable canteenTable);

  Task<CanteenTable?> UpdateAsync(Guid id, CanteenTable canteenTable);

  Task DeleteAsync(Guid id);

  Task<bool> UpdateStatusTableAsync(UpdateCanteenTableStatusDto dto);
}
