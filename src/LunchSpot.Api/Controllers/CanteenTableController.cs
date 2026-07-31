using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CanteenTableController(
  ICanteenTableService canteenTableService,
  ILogger<CanteenTableController> logger)
  : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> GetAll([FromQuery] PaginationQueryDto pagination)
  {
    logger.LogInformation("Fetching canteen tables. PageNumber: {PageNumber}, PageSize: {PageSize}", pagination.PageNumber, pagination.PageSize);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> result =
      await canteenTableService.GetPagedAsync(pagination);

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to fetch canteen tables: {Message}", result.Message);
    return BadRequest(result);

  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetById(Guid id)
  {
    logger.LogInformation("Fetching canteen table by ID: {Id}", id);
    ApiResponseDto<CanteenTableResponseDto> result = await canteenTableService.GetByIdAsync(id);

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to fetch canteen table by ID {Id}: {Message}", id, result.Message);
    return BadRequest(result);
  }

  [HttpGet("canteen/{canteenId:guid}")]
  public async Task<IActionResult> GetByCanteenId(Guid canteenId)
  {
    logger.LogInformation("Fetching canteen tables for Canteen ID: {CanteenId}", canteenId);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> result =
      await canteenTableService.GetByCanteenIdAsync(canteenId);

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to fetch canteen tables for Canteen ID {CanteenId}: {Message}", canteenId, result.Message);
    return BadRequest(result);

  }

  [Authorize]
  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateCanteenTableDto createCanteenTableDto)
  {
    logger.LogInformation("Creating new canteen table with name: {Name}", createCanteenTableDto.Name);
    ApiResponseDto<CanteenTableResponseDto> result = await canteenTableService.CreateCanteenTableAsync(
      createCanteenTableDto
    );

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to create canteen table: {Message}", result.Message);
    return BadRequest(result);

  }

  [Authorize]
  [HttpPut("{id:guid}")]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCanteenTableDto updateCanteenTableDto)
  {
    logger.LogInformation("Updating canteen table with ID: {Id}", id);
    ApiResponseDto<CanteenTableResponseDto> result = await canteenTableService.UpdateCanteenTableAsync(
      id,
      updateCanteenTableDto
    );

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to update canteen table {Id}: {Message}", id, result.Message);
    return BadRequest(result);

  }

  [Authorize]
  [HttpPut("interface/{id:guid}")]
  public async Task<IActionResult> UpdateInterface(Guid id, [FromBody] UpdateCanteenTableInterfaceDto updateCanteenTableInterfaceDto)
  {
    logger.LogInformation("Updating interface for canteen table with ID: {Id}", id);
    ApiResponseDto<CanteenTableResponseDto> result = await canteenTableService.UpdateCanteenTableInterfaceAsync(
      id,
      updateCanteenTableInterfaceDto
    );

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to update interface for canteen table {Id}: {Message}", id, result.Message);
    return BadRequest(result);

  }

  [Authorize]
  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Delete(Guid id)
  {
    logger.LogInformation("Deleting canteen table with ID: {Id}", id);
    ApiResponseDto<bool> result = await canteenTableService.DeleteCanteenTableAsync(id);

    if (result.Success)
    {
      return Ok(result);
    }

    logger.LogWarning("Failed to delete canteen table {Id}: {Message}", id, result.Message);
    return BadRequest(result);

  }
}
