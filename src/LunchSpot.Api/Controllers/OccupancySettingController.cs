using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.OccupancySettingDto;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OccupancySettingController(
  IOccupancySettingService occupancySettingService,
  ILogger<OccupancySettingController> logger)
  : ControllerBase
{
  [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetSetting()
    {
        ApiResponseDto<OccupancySettingResponseDto> result = await occupancySettingService.GetSettingAsync();

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateSetting([FromBody] UpdateOccupancySettingDto updateOccupancySettingDto)
    {
        logger.LogInformation("Updating Occupancy setting.");

        ApiResponseDto<OccupancySettingResponseDto> result = await occupancySettingService.UpdateSettingAsync(updateOccupancySettingDto);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
