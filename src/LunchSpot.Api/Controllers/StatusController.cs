using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController(IStatusService statusService, ILogger<StatusController> logger)
  : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> GetAll() {
    logger.LogInformation("Getting all statuses.");
    ApiResponseDto<List<StatusResponseDto>> result = await statusService.GetAllStatusesAsync();

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpGet("{id:int}")]
  public async Task<IActionResult> GetById(int id) {
    logger.LogInformation("Getting status by ID: {id}", id);
    
    ApiResponseDto<StatusResponseDto> result = await statusService.GetStatusByIdAsync(id);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }
}
