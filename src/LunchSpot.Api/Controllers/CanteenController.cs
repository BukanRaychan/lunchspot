using LunchSpot.Core.DTOs.CanteenDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CanteenController(
  ICanteenService canteenService,
  ILogger<CanteenController> logger)
  : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> GetAll([FromQuery] PaginationQueryDto pagination)
  {
    logger.LogInformation("Getting all canteens.");

    ApiResponseDto<PagedResponseDto<CanteenResponseDto>> result =
      await canteenService.GetPagedAsync(pagination);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetById(Guid id)
  {
    logger.LogInformation("Getting canteen by ID: {id}", id);

    ApiResponseDto<CanteenDetailsResponseDto> result = await canteenService.GetCanteenByIdAsync(id);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [Authorize]
  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateCanteenDto createCanteenDto)
  {
    logger.LogInformation("Creating canteen.");

    ApiResponseDto<CanteenResponseDto> result = await canteenService.CreateCanteenAsync(
      createCanteenDto
    );

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [Authorize]
  [HttpPut("{id:guid}")]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCanteenDto updateCanteenDto)
  {
    logger.LogInformation("Updating canteen with ID: {id}", id);

    ApiResponseDto<CanteenResponseDto> result = await canteenService.UpdateCanteenAsync(
      id,
      updateCanteenDto
    );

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
    logger.LogInformation("Deleting canteen with ID: {id}", id);

    ApiResponseDto<bool> result = await canteenService.DeleteCanteenAsync(id);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }
}
