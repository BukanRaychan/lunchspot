using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CameraSettingController(
  ICameraSettingService cameraSettingService,
  ILogger<CameraSettingController> logger)
  : ControllerBase
{
  [HttpGet("{id:guid}")]
  [Authorize]
  public async Task<IActionResult> GetById(Guid id)
  {
    logger.LogInformation("Getting camera setting by ID: {id}", id);
    
    ApiResponseDto<CameraSettingResponseDto> result = await cameraSettingService.GetCameraSettingByIdAsync(id);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpGet("canteen/{canteenId:guid}")]
  [Authorize]
  public async Task<IActionResult> GetByCanteenId(Guid canteenId)
  {
    logger.LogInformation("Getting camera setting by canteen ID: {canteenId}", canteenId);

    ApiResponseDto<CameraSettingResponseDto> result = await cameraSettingService.GetCameraSettingByCanteenIdAsync(canteenId);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpPost]
  [Authorize]
  public async Task<IActionResult> Create([FromBody] CreateCameraSettingDto createCameraSettingDto)
  {
    ApiResponseDto<CameraSettingResponseDto> result = await cameraSettingService.CreateCameraSettingAsync(createCameraSettingDto);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpPut("{id:guid}")]
  [Authorize]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCameraSettingDto updateCameraDto)
  {
    ApiResponseDto<CameraSettingResponseDto> result = await cameraSettingService.UpdateCameraSettingAsync(id, updateCameraDto);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [Authorize]
  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Delete(Guid id)
  {
    logger.LogInformation("Deleting camera setting with ID: {id}", id);
    ApiResponseDto<bool> result = await cameraSettingService.DeleteCameraSettingAsync(id);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }
}
