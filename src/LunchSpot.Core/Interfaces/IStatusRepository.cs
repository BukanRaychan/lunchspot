using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface IStatusRepository
{
  Task<List<Status>> GetAllAsync();
  
  Task<Status?> GetById(int id);
}
