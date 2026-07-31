using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface ICameraSettingRepository
{
  Task<List<CameraSetting>> GetAllAsync();

  Task<CameraSetting?> GetById(Guid id);

  Task<CameraSetting?> GetByCanteenId(Guid canteenTableId);

  Task<CameraSetting> CreateAsync(CameraSetting camera);

  Task<CameraSetting?> UpdateAsync(Guid id, CameraSetting camera);

  Task DeleteAsync(Guid id);

  Task<bool> IsExist(Guid id);
}
