using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Repositories;

public class StatusRepository(AppDbContext context) : IStatusRepository
{
  public async Task<List<Status>> GetAllAsync()
  {
    return await context.Statuses.ToListAsync();
  }

  public async Task<Status?> GetById(int id)
  {
    return await context.Statuses.FindAsync(id);
  }
}
