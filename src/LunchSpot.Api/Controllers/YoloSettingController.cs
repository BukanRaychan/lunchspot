using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.YoloSettingDto;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YoloSettingController(IYoloSettingService yoloSettingService, ILogger<YoloSettingController> logger)
  : ControllerBase
{
  [HttpGet]
  [Authorize]
  public async Task<IActionResult> GetSetting()
  {
    ApiResponseDto<YoloSettingResponseDto> result = await yoloSettingService.GetSettingAsync();

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpPut]
  [Authorize]
  public async Task<IActionResult> UpdateSetting([FromBody] UpdateYoloSettingDto updateYoloSettingDto)
  {
    logger.LogInformation("Updating YOLO setting.");

    ApiResponseDto<YoloSettingResponseDto> result = await yoloSettingService.UpdateSettingAsync(updateYoloSettingDto);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }
}
