using Microsoft.AspNetCore.Identity;

namespace LunchSpot.Core.Models;

public class ApplicationUser : IdentityUser
{
  public DateTime CreatedAt { get; init; }
}
